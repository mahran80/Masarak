import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { environment } from '../../../environments/environment';
import { ChatSignalRService } from './signalr';

const { mockHubState, MockHubConnectionBuilder } = vi.hoisted(() => {
  const handlers = new Map<string, (...args: any[]) => void>();

  const startMock = vi.fn();
  const invokeMock = vi.fn();
  const stopMock = vi.fn();
  const withUrlMock = vi.fn();
  const withAutomaticReconnectMock = vi.fn();
  const buildMock = vi.fn();

  class HubConnectionBuilder {
    constructor() {
      mockHubState.latestBuilder = this;
    }

    withUrl = withUrlMock.mockImplementation((url: string, options?: any) => {
      mockHubState.capturedUrl = url;
      mockHubState.capturedOptions = options;
      return this;
    });

    withAutomaticReconnect = withAutomaticReconnectMock.mockImplementation(() => {
      mockHubState.automaticReconnectConfigured = true;
      return this;
    });

    build = buildMock.mockImplementation(() => {
      const connection = {
        on: vi.fn((event: string, handler: (...args: any[]) => void) => {
          handlers.set(event, handler);
        }),
        start: startMock,
        invoke: invokeMock,
        stop: stopMock,
      };
      mockHubState.latestConnection = connection;
      return connection;
    });
  }

  const mockHubState = {
    handlers,
    startMock,
    invokeMock,
    stopMock,
    withUrlMock,
    withAutomaticReconnectMock,
    buildMock,
    latestBuilder: null as HubConnectionBuilder | null,
    latestConnection: null as any,
    capturedUrl: null as string | null,
    capturedOptions: null as any,
    automaticReconnectConfigured: false,
  };

  return { mockHubState, MockHubConnectionBuilder: HubConnectionBuilder };
});

vi.mock('@microsoft/signalr', () => ({
  HubConnectionBuilder: MockHubConnectionBuilder,
}));

describe('ChatSignalRService', () => {
  let service: ChatSignalRService;

  beforeEach(() => {
    mockHubState.handlers.clear();
    mockHubState.latestBuilder = null;
    mockHubState.latestConnection = null;
    mockHubState.capturedUrl = null;
    mockHubState.capturedOptions = null;
    mockHubState.automaticReconnectConfigured = false;
    mockHubState.startMock.mockReset().mockResolvedValue(undefined);
    mockHubState.invokeMock.mockReset().mockResolvedValue(undefined);
    mockHubState.stopMock.mockReset().mockResolvedValue(undefined);
    mockHubState.withUrlMock.mockClear();
    mockHubState.withAutomaticReconnectMock.mockClear();
    mockHubState.buildMock.mockClear();

    TestBed.configureTestingModule({
      providers: [ChatSignalRService],
    });
    service = TestBed.inject(ChatSignalRService);
  });

  it('should be created and have initial null emissions', () => {
    expect(service).toBeTruthy();

    const msgSub = service.messages$.subscribe((val) => expect(val).toBeNull());
    const joinedSub = service.userJoined$.subscribe((val) => expect(val).toBeNull());
    const leftSub = service.userLeft$.subscribe((val) => expect(val).toBeNull());

    msgSub.unsubscribe();
    joinedSub.unsubscribe();
    leftSub.unsubscribe();
    expect(mockHubState.latestBuilder).toBeNull();
  });

  it('should start connection and configure hub builder with token and handlers', async () => {
    const token = 'unit-test-token';
    await service.startConnection(token);

    const expectedUrl = `${environment.apiUrl.replace('/api', '')}/hubs/chat`;
    expect(mockHubState.capturedUrl).toBe(expectedUrl);
    expect(typeof mockHubState.capturedOptions?.accessTokenFactory).toBe('function');
    expect(mockHubState.capturedOptions.accessTokenFactory()).toBe(token);
    expect(mockHubState.automaticReconnectConfigured).toBe(true);
    expect(mockHubState.handlers.has('ReceiveMessage')).toBe(true);
    expect(mockHubState.handlers.has('UserJoined')).toBe(true);
    expect(mockHubState.handlers.has('UserLeft')).toBe(true);
    expect(mockHubState.startMock).toHaveBeenCalledTimes(1);
  });

  it('should forward received messages and user joined/left events to subjects', async () => {
    await service.startConnection('unit-test-token');

    let currentMsg: any = null;
    let currentJoined: string | null = null;
    let currentLeft: string | null = null;

    const msgSub = service.messages$.subscribe((val) => (currentMsg = val));
    const joinedSub = service.userJoined$.subscribe((val) => (currentJoined = val));
    const leftSub = service.userLeft$.subscribe((val) => (currentLeft = val));

    const testMsg = { roomId: 7, content: 'hello' };
    const onReceive = mockHubState.handlers.get('ReceiveMessage');
    expect(onReceive).toBeDefined();
    onReceive!(testMsg);

    expect(currentMsg).toEqual(testMsg);
    expect(currentJoined).toBeNull();
    expect(currentLeft).toBeNull();

    const onJoined = mockHubState.handlers.get('UserJoined');
    expect(onJoined).toBeDefined();
    onJoined!('student-test');

    expect(currentJoined).toBe('student-test');
    expect(currentMsg).toEqual(testMsg);
    expect(currentLeft).toBeNull();

    const onLeft = mockHubState.handlers.get('UserLeft');
    expect(onLeft).toBeDefined();
    onLeft!('teacher-test');

    expect(currentLeft).toBe('teacher-test');
    expect(currentMsg).toEqual(testMsg);
    expect(currentJoined).toBe('student-test');

    msgSub.unsubscribe();
    joinedSub.unsubscribe();
    leftSub.unsubscribe();
  });

  it('should forward joinRoom, leaveRoom, and sendMessage invocations to hub connection', async () => {
    await service.startConnection('unit-test-token');

    mockHubState.invokeMock.mockResolvedValue('join-ok');
    const joinRes = await service.joinRoom(7);
    expect(mockHubState.invokeMock).toHaveBeenCalledWith('JoinRoom', 7);
    expect(joinRes).toBe('join-ok');

    mockHubState.invokeMock.mockResolvedValue('leave-ok');
    const leaveRes = await service.leaveRoom(7);
    expect(mockHubState.invokeMock).toHaveBeenCalledWith('LeaveRoom', 7);
    expect(leaveRes).toBe('leave-ok');

    mockHubState.invokeMock.mockResolvedValue('send-ok');
    const sendRes = await service.sendMessage(7, 'hello');
    expect(mockHubState.invokeMock).toHaveBeenCalledWith('SendMessage', 7, 'hello');
    expect(sendRes).toBe('send-ok');
  });

  it('should return undefined before connection is started without throwing', () => {
    expect(service.joinRoom(7)).toBeUndefined();
    expect(service.leaveRoom(7)).toBeUndefined();
    expect(service.sendMessage(7, 'hello')).toBeUndefined();
    expect(service.stopConnection()).toBeUndefined();
    expect(mockHubState.invokeMock).not.toHaveBeenCalled();
    expect(mockHubState.stopMock).not.toHaveBeenCalled();
  });

  it('should propagate connection start rejection', async () => {
    const startError = new Error('Connection failed');
    mockHubState.startMock.mockRejectedValue(startError);

    await expect(service.startConnection('unit-test-token')).rejects.toThrow('Connection failed');
  });

  it('should propagate invoke rejections from joinRoom, leaveRoom, and sendMessage', async () => {
    await service.startConnection('unit-test-token');

    mockHubState.invokeMock.mockRejectedValue(new Error('Join error'));
    await expect(service.joinRoom(7)).rejects.toThrow('Join error');

    mockHubState.invokeMock.mockRejectedValue(new Error('Leave error'));
    await expect(service.leaveRoom(7)).rejects.toThrow('Leave error');

    mockHubState.invokeMock.mockRejectedValue(new Error('Send error'));
    await expect(service.sendMessage(7, 'hello')).rejects.toThrow('Send error');
  });

  it('should call stop on hub connection and propagate results or rejections', async () => {
    await service.startConnection('unit-test-token');

    mockHubState.stopMock.mockResolvedValue('stopped');
    const stopRes = await service.stopConnection();
    expect(mockHubState.stopMock).toHaveBeenCalledTimes(1);
    expect(stopRes).toBe('stopped');

    mockHubState.stopMock.mockRejectedValue(new Error('Stop error'));
    await expect(service.stopConnection()).rejects.toThrow('Stop error');
  });

  it('should forward boundary parameters unchanged without added validation', async () => {
    await service.startConnection('');
    expect(mockHubState.capturedOptions?.accessTokenFactory()).toBe('');

    mockHubState.invokeMock.mockResolvedValue(undefined);
    await service.sendMessage(0, '');
    expect(mockHubState.invokeMock).toHaveBeenCalledWith('SendMessage', 0, '');
  });
});
