import { Component, inject, signal } from '@angular/core';
import { LucideX } from '@lucide/angular';
import { BaseModalComponent } from '../base-modal';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { CategoryService } from './category.service';
import { catchError, defaultIfEmpty, finalize, map, of } from 'rxjs';
import { LoaderService } from '../../../services/loader.service';
import { NotificationService } from '../../../services/notification.service';

@Component({
  selector: 'app-create-category-modal',
  standalone: true,
  imports: [ReactiveFormsModule, LucideX],
  templateUrl: './create-category-modal.component.html',
  styleUrl: './create-category-modal.component.scss',
})
export class CreateCategoryModalComponent extends BaseModalComponent<unknown> {
  private fb = inject(FormBuilder);
  private categoryService = inject(CategoryService);
  private loaderService = inject(LoaderService);
  private notificationService = inject(NotificationService);
  public form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
  });

  isSubmitting = signal(false);

  submit() {
    if (this.form.invalid || this.isSubmitting()) return;
    this.loaderService.busy();
    this.isSubmitting.set(true);
    const dto = this.form.value;
    this.categoryService
      .createCategory(dto)
      .pipe(
        map(() => true),
        catchError(() => of(false)),
        defaultIfEmpty(false),
        finalize(() => {
          this.isSubmitting.set(false);
          this.loaderService.idle();
        }),
      )
      .subscribe((created) => {
        if (created) {
          this.close(created);
        } else {
          this.notificationService.error('Не вдалося створити категорію');
        }
      });
  }
}
