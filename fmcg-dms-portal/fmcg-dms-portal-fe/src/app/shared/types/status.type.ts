export type UiStatus =
  | 'draft'
  | 'pending'
  | 'approved'
  | 'rejected'
  | 'active'
  | 'inactive'
  | 'completed'
  | 'cancelled'
  | 'success'
  | 'warning'
  | 'error'
  | 'info'
  | 'default';

export type UiSize = 'small' | 'middle' | 'large';

export type UiButtonType = 'primary' | 'default' | 'dashed' | 'text' | 'link';

export const STATUS_COLOR_MAP: Record<UiStatus, string> = {
  draft: 'default',
  pending: 'processing',
  approved: 'success',
  rejected: 'error',
  active: 'success',
  inactive: 'default',
  completed: 'success',
  cancelled: 'default',
  success: 'success',
  warning: 'warning',
  error: 'error',
  info: 'processing',
  default: 'default',
};

export const STATUS_LABEL_MAP: Record<UiStatus, string> = {
  draft: 'Nháp',
  pending: 'Chờ duyệt',
  approved: 'Đã duyệt',
  rejected: 'Từ chối',
  active: 'Hoạt động',
  inactive: 'Ngưng',
  completed: 'Hoàn thành',
  cancelled: 'Đã hủy',
  success: 'Thành công',
  warning: 'Cảnh báo',
  error: 'Lỗi',
  info: 'Thông tin',
  default: 'Mặc định',
};
