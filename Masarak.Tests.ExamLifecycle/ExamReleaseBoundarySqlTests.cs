using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Masarak.Application.DTOs;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class ExamReleaseBoundarySqlTests(ExamLifecycleFixture fixture)
    : IClassFixture<ExamLifecycleFixture>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [SqlConnectedFact]
    public async Task ReleaseBoundary_BeforeAndAtEndTime_EnforcesResultReleaseAndParentLinkAuthorization()
    {
        fixture.SubscriptionAccessMock
            .Setup(s => s.HasActiveSubscriptionAsync(fixture.SeededStudentUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        int linkedParentUserId;
        int unlinkedParentUserId;

        using (var seedScope = fixture.CreateServiceScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<Context>();

            var parentRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == AppRoles.Parent);
            if (parentRole == null)
            {
                parentRole = new Role { Name = AppRoles.Parent };
                db.Roles.Add(parentRole);
                await db.SaveChangesAsync();
            }

            var linkedParentUser = new User
            {
                RoleId = parentRole.RoleId,
                FullName = "Exm Linked Parent",
                Email = $"linked.parent.{Guid.NewGuid():N}@masarak.test",
                PasswordHash = "synthetic-test-hash",
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = fixture.FixedUtcNow
            };

            var unlinkedParentUser = new User
            {
                RoleId = parentRole.RoleId,
                FullName = "Exm Unlinked Parent",
                Email = $"unlinked.parent.{Guid.NewGuid():N}@masarak.test",
                PasswordHash = "synthetic-test-hash",
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = fixture.FixedUtcNow
            };

            db.Users.AddRange(linkedParentUser, unlinkedParentUser);
            await db.SaveChangesAsync();

            db.ParentStudentLinks.Add(new ParentStudentLink
            {
                ParentUserId = linkedParentUser.UserId,
                StudentUserId = fixture.SeededStudentUserId,
                LinkedAt = fixture.FixedUtcNow
            });
            await db.SaveChangesAsync();

            linkedParentUserId = linkedParentUser.UserId;
            unlinkedParentUserId = unlinkedParentUser.UserId;
        }

        var (exam, mcq) = await fixture.SeedPublishedExamAsync(
            title: "EXM-01 Release Boundary",
            startTimeUtc: fixture.FixedUtcNow.AddMinutes(-10),
            endTimeUtc: fixture.FixedUtcNow.AddMinutes(30),
            durationMinutes: 30,
            includeTrueFalseQuestion: false);

        using var studentClient = fixture.CreateAuthorizedStudentClient();
        using var linkedParentClient = CreateParentClient(linkedParentUserId);
        using var unlinkedParentClient = CreateParentClient(unlinkedParentUserId);

        fixture.TimeProvider.SetUtcNow(new DateTimeOffset(fixture.FixedUtcNow, TimeSpan.Zero));

        var startResponse = await studentClient.PostAsync(
            $"/api/student/assessment/exams/{exam.ExamId}/start",
            content: null);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);
        var attempt = await startResponse.Content.ReadFromJsonAsync<ExamAttemptDto>(JsonOptions);
        Assert.NotNull(attempt);

        using var saveForm = new MultipartFormDataContent
        {
            { new StringContent(mcq.QuestionId.ToString()), "QuestionId" },
            { new StringContent("A"), "SelectedOptionId" },
            { new StringContent("0"), "ExpectedRevision" }
        };
        var saveResponse = await studentClient.PostAsync(
            $"/api/student/assessment/student-exams/{attempt.StudentExamId}/answers",
            saveForm);
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        var submitResponse = await studentClient.PostAsync(
            $"/api/student/assessment/student-exams/{attempt.StudentExamId}/submit",
            content: null);
        Assert.Equal(HttpStatusCode.OK, submitResponse.StatusCode);

        // Before release: exam.EndTime minus 1 MSSQL datetime2 tick (100ns)
        fixture.TimeProvider.SetUtcNow(new DateTimeOffset(exam.EndTime.AddTicks(-1), TimeSpan.Zero));

        var preReleaseResultResponse = await studentClient.GetAsync(
            $"/api/student/assessment/student-exams/{attempt.StudentExamId}/result");
        Assert.Equal(HttpStatusCode.OK, preReleaseResultResponse.StatusCode);

        var preReleaseRawJson = await preReleaseResultResponse.Content.ReadAsStringAsync();
        using (var doc = JsonDocument.Parse(preReleaseRawJson))
        {
            var root = doc.RootElement;
            Assert.False(root.GetProperty("isReleased").GetBoolean());
            Assert.Equal(JsonValueKind.Null, root.GetProperty("finalScore").ValueKind);
            Assert.Equal(JsonValueKind.Null, root.GetProperty("percentage").ValueKind);

            if (root.TryGetProperty("answers", out var answersElement) &&
                answersElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var answer in answersElement.EnumerateArray())
                {
                    if (answer.TryGetProperty("correctAnswer", out var correctAnswer))
                    {
                        Assert.Equal(JsonValueKind.Null, correctAnswer.ValueKind);
                    }
                }
            }
        }

        var preReleaseLinkedGradesResponse = await linkedParentClient.GetAsync(
            $"/api/parent/children/{fixture.SeededStudentUserId}/grades?academicYear=2026");
        Assert.Equal(HttpStatusCode.OK, preReleaseLinkedGradesResponse.StatusCode);
        var preReleasePerformance = await preReleaseLinkedGradesResponse.Content
            .ReadFromJsonAsync<List<SubjectPerformanceDto>>(JsonOptions);
        Assert.NotNull(preReleasePerformance);
        Assert.All(preReleasePerformance, p =>
        {
            Assert.Equal(0, p.TotalExamsTaken);
            Assert.Equal(0m, p.AverageExamScore);
        });

        var preReleaseUnlinkedResponse = await unlinkedParentClient.GetAsync(
            $"/api/parent/children/{fixture.SeededStudentUserId}/grades?academicYear=2026");
        Assert.Equal(HttpStatusCode.Forbidden, preReleaseUnlinkedResponse.StatusCode);

        // At exact release equality: exam.EndTime
        fixture.TimeProvider.SetUtcNow(new DateTimeOffset(exam.EndTime, TimeSpan.Zero));

        var releasedResultResponse = await studentClient.GetAsync(
            $"/api/student/assessment/student-exams/{attempt.StudentExamId}/result");
        Assert.Equal(HttpStatusCode.OK, releasedResultResponse.StatusCode);
        var releasedResult = await releasedResultResponse.Content.ReadFromJsonAsync<ExamResultDto>(JsonOptions);
        Assert.NotNull(releasedResult);
        Assert.True(releasedResult.IsReleased);
        Assert.Equal(100m, releasedResult.Percentage);

        var releasedCanonicalResponse = await linkedParentClient.GetAsync(
            $"/api/parent/children/{fixture.SeededStudentUserId}/grades?academicYear=2026");
        Assert.Equal(HttpStatusCode.OK, releasedCanonicalResponse.StatusCode);
        var releasedCanonicalPerformance = await releasedCanonicalResponse.Content
            .ReadFromJsonAsync<List<SubjectPerformanceDto>>(JsonOptions);
        Assert.NotNull(releasedCanonicalPerformance);
        Assert.Contains(releasedCanonicalPerformance, p => p.TotalExamsTaken == 1 && p.AverageExamScore == 100m);

        var releasedLegacyResponse = await linkedParentClient.GetAsync(
            $"/api/parent/children/{fixture.SeededStudentUserId}/grades?academicYear=2026-2027");
        Assert.Equal(HttpStatusCode.OK, releasedLegacyResponse.StatusCode);
        var releasedLegacyPerformance = await releasedLegacyResponse.Content
            .ReadFromJsonAsync<List<SubjectPerformanceDto>>(JsonOptions);
        Assert.NotNull(releasedLegacyPerformance);
        Assert.Contains(releasedLegacyPerformance, p => p.TotalExamsTaken == 1 && p.AverageExamScore == 100m);

        var releasedUnlinkedResponse = await unlinkedParentClient.GetAsync(
            $"/api/parent/children/{fixture.SeededStudentUserId}/grades?academicYear=2026");
        Assert.Equal(HttpStatusCode.Forbidden, releasedUnlinkedResponse.StatusCode);

        // Remove parent link in an independent SQL scope and verify 403 on re-read
        using (var removeScope = fixture.CreateServiceScope())
        {
            var db = removeScope.ServiceProvider.GetRequiredService<Context>();
            var link = await db.ParentStudentLinks.FirstOrDefaultAsync(
                l => l.ParentUserId == linkedParentUserId && l.StudentUserId == fixture.SeededStudentUserId);
            Assert.NotNull(link);
            db.ParentStudentLinks.Remove(link);
            await db.SaveChangesAsync();
        }

        var postUnlinkResponse = await linkedParentClient.GetAsync(
            $"/api/parent/children/{fixture.SeededStudentUserId}/grades?academicYear=2026");
        Assert.Equal(HttpStatusCode.Forbidden, postUnlinkResponse.StatusCode);
    }

    private HttpClient CreateParentClient(int parentUserId)
    {
        var client = fixture.CreateAnonymousClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.DefaultRequestHeaders.Add(ExamLifecycleFixture.TestUserIdHeader, parentUserId.ToString());
        client.DefaultRequestHeaders.Add(ExamLifecycleFixture.TestRoleHeader, AppRoles.Parent);
        return client;
    }
}
