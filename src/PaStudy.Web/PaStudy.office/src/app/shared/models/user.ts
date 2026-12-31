import { UserRole } from '../enums/userRole';

export interface User {
  [prop: string]: any;

  id: string;
  firstName: string;
  lastName: string;
  middleName: string;
  dateOfBirth: Date | null;
  email: string | null;
  avatar?: string;
  roles?: any[];
  permissions?: any[];
  role: UserRole;
  groupId: number;
  phoneNumber: string | null;
}
