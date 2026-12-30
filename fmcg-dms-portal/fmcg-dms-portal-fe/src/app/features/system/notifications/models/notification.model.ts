export interface AppNotification {
  id: string;
  type: any;
  title: any;
  body: any;
  isRead: any;
  createdAtUtc: any;
}
export interface CreateAppNotificationRequest {
  userId?: any;
  type?: any;
  title?: any;
  body?: any;
  link?: any;
}
