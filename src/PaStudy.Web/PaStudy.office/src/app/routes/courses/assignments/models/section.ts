import { Assignment } from './assignment-item';

export type SectionAssignment = Pick<
  Assignment,
  'id' | 'title' | 'assignmentType' | 'status'
>;

export interface Section {
  id?: number;
  title: string;
  description: string;
  order?: number;
  courseId: number;
  assignments?: SectionAssignment[];
}
