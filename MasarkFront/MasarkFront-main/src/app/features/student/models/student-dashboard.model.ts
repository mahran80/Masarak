import { PlanType } from '../../../core/models/subscription.model';
import { StudentAttendanceSummary } from './student-attendance.model';
import { StudentClass } from './student-class.model';
import { StudentCourse } from './student-course.model';
import { StudentPerformance } from './student-performance.model';
import { StudentProfile } from './student-profile.model';
import { StudentScheduleSession } from './student-schedule.model';

export type StudentPlacementState = 'placed' | 'active_unplaced' | 'inactive_unplaced';

export interface StudentDashboardData {
  profile: StudentProfile;
  classInfo: StudentClass | null;
  courses: StudentCourse[];
  schedule: StudentScheduleSession[];
  attendance: StudentAttendanceSummary;
  performance: StudentPerformance[];
  placementState?: StudentPlacementState;
  planType?: PlanType;
}
