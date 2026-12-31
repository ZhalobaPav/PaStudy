import { NgModule } from '@angular/core';
import {
  LucideArrowLeft,
  LucideBookOpen,
  LucideCalendar,
  LucideCheck,
  LucideClock,
  LucideFileText,
  LucideListChecks,
} from '@lucide/angular';
import { ReactiveFormsModule } from '@angular/forms';
import { AssignmentRoutingModule } from './assignment.routing-module';
import { AssignmentListComponent } from './assignment-list/assignment-list.component';
import { AssignmentItemComponent } from './assignment-item/assignment-item.component';
import { RouterLink } from '@angular/router';
import { PaInputComponent } from '../../../shared/components/pa-input/pa-input.component';
import { SectionItemComponent } from './section-item/section-item.component';
import { AssignmentDetailsComponent } from './assignment-details/assignment-details.component';
import { DatePipe } from '@angular/common';
import { AssignmentStatusComponent } from './assignment-status/assignment-status.component';
import { TaskSubmissionComponent } from './submissions/task-submission/task-submission.component';
import { TeacherSubmissionComponent } from './submissions/teacher-submission/teacher-submission.component';

@NgModule({
  declarations: [
    AssignmentListComponent,
    AssignmentItemComponent,
    SectionItemComponent,
    AssignmentDetailsComponent,
  ],
  imports: [
    ReactiveFormsModule,
    AssignmentRoutingModule,
    RouterLink,
    PaInputComponent,
    DatePipe,
    AssignmentStatusComponent,
    TaskSubmissionComponent,
    TeacherSubmissionComponent,
    LucideArrowLeft,
    LucideBookOpen,
    LucideCalendar,
    LucideCheck,
    LucideClock,
    LucideFileText,
    LucideListChecks,
  ],
  exports: [AssignmentListComponent],
})
export class AssignmentModule {}
