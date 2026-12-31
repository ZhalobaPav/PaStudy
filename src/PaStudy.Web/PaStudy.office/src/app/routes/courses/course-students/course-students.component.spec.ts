import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { of } from 'rxjs';
import { FetchOptions } from '../../../shared/components/table/models/table.models';
import { AuthService } from '../../auth/auth.service';
import { UserFilter } from '../../users/models/user-filter';
import { UserService } from '../../users/user.service';
import { CourseStudentsComponent } from './course-students.component';

describe('CourseStudentsComponent', () => {
  it('searches among the students of the opened course', () => {
    const userService = jasmine.createSpyObj('UserService', ['fetchUsers']);
    userService.fetchUsers.and.returnValue(of([]));
    TestBed.configureTestingModule({
      providers: [
        CourseStudentsComponent,
        { provide: UserService, useValue: userService },
        { provide: AuthService, useValue: { isTeacher: () => true } },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: '7' }) } },
        },
      ],
    });

    TestBed.inject(CourseStudentsComponent).fetchUsers({
      searchTerm: 'Іван',
    } as FetchOptions<UserFilter>);

    expect(userService.fetchUsers).toHaveBeenCalledOnceWith(
      jasmine.objectContaining({ courseId: 7, searchTerm: 'Іван' }),
    );
  });
});
