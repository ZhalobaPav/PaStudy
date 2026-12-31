import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { TestBed } from '@angular/core/testing';
import { EMPTY, Observable, of, throwError } from 'rxjs';
import { LoaderService } from '../../../services/loader.service';
import { NotificationService } from '../../../services/notification.service';
import { CategoryService } from './category.service';
import { CreateCategoryModalComponent } from './create-category-modal.component';

describe('CreateCategoryModalComponent', () => {
  const dialogRef = jasmine.createSpyObj('DialogRef', ['close']);
  const notifications = jasmine.createSpyObj('NotificationService', ['error']);

  function submit(response: Observable<unknown>) {
    dialogRef.close.calls.reset();
    notifications.error.calls.reset();
    TestBed.configureTestingModule({
      providers: [
        CreateCategoryModalComponent,
        { provide: DialogRef, useValue: dialogRef },
        { provide: DIALOG_DATA, useValue: {} },
        { provide: NotificationService, useValue: notifications },
        {
          provide: LoaderService,
          useValue: jasmine.createSpyObj('LoaderService', ['busy', 'idle']),
        },
        {
          provide: CategoryService,
          useValue: { createCategory: () => response },
        },
      ],
    });
    const component = TestBed.inject(CreateCategoryModalComponent);
    component.form.setValue({ name: 'Фізика' });
    component.submit();
    return component;
  }

  it('closes after the category is created', () => {
    submit(of(null));

    expect(dialogRef.close).toHaveBeenCalled();
    expect(notifications.error).not.toHaveBeenCalled();
  });

  const failures: [string, Observable<unknown>][] = [
    ['fails', throwError(() => new Error())],
    ['completes without a response', EMPTY],
  ];
  failures.forEach(([situation, response]) =>
    it(`stays open and can be submitted again when the request ${situation}`, () => {
      const component = submit(response);

      expect(component.isSubmitting()).toBeFalse();
      expect(dialogRef.close).not.toHaveBeenCalled();
      expect(notifications.error).toHaveBeenCalledTimes(1);
    }),
  );
});
