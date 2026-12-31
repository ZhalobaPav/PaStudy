import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { of } from 'rxjs';
import { LoaderService } from '../../../shared/services/loader.service';
import { CourseService } from '../course.service';
import { TeacherGradebookDto } from '../models/teacher-gradebook';
import { StudentGradebookComponent } from './student-gradebook.component';

describe('StudentGradebookComponent', () => {
  const rows = [
    { studentFullName: 'Мельник Іван' },
    { studentFullName: 'Шевченко Марія' },
  ] as TeacherGradebookDto[];

  function create() {
    TestBed.configureTestingModule({
      providers: [
        StudentGradebookComponent,
        {
          provide: CourseService,
          useValue: { fetchGradebook: () => of(rows) },
        },
        {
          provide: LoaderService,
          useValue: jasmine.createSpyObj('LoaderService', ['busy', 'idle']),
        },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: '1' }) } },
        },
      ],
    });
    return TestBed.inject(StudentGradebookComponent);
  }

  it('shows all students without a search', () => {
    const component = create();

    component.fetchGradebook({});

    expect(component.visibleRows()).toEqual(rows);
  });

  it('shows only the students whose name contains the search text', () => {
    const component = create();

    component.fetchGradebook({ searchTerm: ' іван' });

    expect(component.visibleRows()).toEqual([rows[0]]);
  });
});
