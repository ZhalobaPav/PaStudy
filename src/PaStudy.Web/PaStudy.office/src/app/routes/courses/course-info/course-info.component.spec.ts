import { NO_ERRORS_SCHEMA } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { of } from 'rxjs';
import { CategoryService } from '../../../shared/components/modals/create-category-modal/category.service';
import { CourseService } from '../course.service';
import { CourseInfoComponent } from './course-info.component';

describe('CourseInfoComponent', () => {
  it('saves the category chosen in the form', () => {
    const courseService = jasmine.createSpyObj('CourseService', [
      'updateCourse',
    ]);
    courseService.updateCourse.and.returnValue(of(null));
    TestBed.configureTestingModule({
      declarations: [CourseInfoComponent],
      imports: [ReactiveFormsModule],
      schemas: [NO_ERRORS_SCHEMA],
      providers: [
        { provide: CourseService, useValue: courseService },
        { provide: CategoryService, useValue: { getCategories: () => of([]) } },
      ],
    });
    const fixture = TestBed.createComponent(CourseInfoComponent);
    fixture.componentRef.setInput('course', {
      id: 3,
      title: 'Алгебра',
      description: 'Опис',
      categoryId: 1,
    });
    fixture.componentRef.setInput('isEditMode', false);
    fixture.detectChanges();

    fixture.componentInstance.infoForm.patchValue({ categoryId: 2 });
    fixture.componentInstance.saveInfo();

    expect(courseService.updateCourse).toHaveBeenCalledOnceWith(
      3,
      'Алгебра',
      'Опис',
      2,
    );
  });
});
