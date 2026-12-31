import { Component, computed, inject, Input, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { take, tap } from 'rxjs';
import { FetchOptions } from '../../../shared/components/table/models/table.models';
import { User } from '../../../shared/models/user';
import { AuthService } from '../../auth/auth.service';
import { FilterUserProfile } from '../../users/enums/filterUserProfile';
import { getUserTableConfig } from '../../users/helpers/user-list-table.config';
import { UserFilter } from '../../users/models/user-filter';
import { UserService } from '../../users/user.service';

@Component({
  selector: 'app-course-students',
  templateUrl: './course-students.component.html',
  styleUrl: './course-students.component.scss',
  standalone: false,
})
export class CourseStudentsComponent {
  private userService = inject(UserService);
  private route = inject(ActivatedRoute);
  private authService = inject(AuthService);
  public users = signal<User[]>([]);
  @Input() isEditMode!: boolean;

  public isTeacher = computed(() => this.authService.isTeacher());
  public tableConfig = getUserTableConfig(this.isTeacher());
  public fetchUsers({
    searchTerm,
    pageNumber,
    pageSize,
  }: FetchOptions<UserFilter>) {
    const courseId = this.route.snapshot.paramMap.get('id');
    if (!courseId) {
      throw new Error('No course id');
    }
    const filters: UserFilter = {
      filterUserProfile: FilterUserProfile.OnlyStudents,
      courseId: +courseId,
      searchTerm,
    };
    const options: FetchOptions<UserFilter> = {
      ...filters,
      pageNumber,
      pageSize,
      filters: undefined,
    };
    this.userService
      .fetchUsers(options)
      .pipe(
        take(1),
        tap((response) => {
          this.users.set(response);
        }),
      )
      .subscribe();
  }
}
