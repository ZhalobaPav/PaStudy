import { BaseFilter } from '../../../shared/models/base/base-filter-model';
import { CourseQuantity } from '../../../shared/enums/course-quantity-type';

export interface CoursesFilter extends BaseFilter {
  courseId?: number;
  courseQuantity: CourseQuantity;
}
