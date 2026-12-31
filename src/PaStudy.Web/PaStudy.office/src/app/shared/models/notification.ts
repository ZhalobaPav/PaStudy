export interface Notification {
  id: number;
  title: string;
  message: string;
  type: NotificationType;
  clickActionUrl?: string | null;
  recipientUserId?: string | null;
  courseId?: number | null;
  isRead: boolean;
}

export enum NotificationType {
  CourseInvitation = 1,
  NewAssignment = 2,
  GradeReceived = 3,
  GeneralAnnouncement = 4,
  SubmissionUploaded = 5,
}
