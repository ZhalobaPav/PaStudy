import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { LucideChevronDown, LucideX } from '@lucide/angular';
import { PaInputComponent } from '../../pa-input/pa-input.component';
import { BaseModalComponent } from '../base-modal';
import { MatMenuModule } from '@angular/material/menu';

import {
  FormArray,
  FormBuilder,
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ModalService } from '../modal.service';
import { QuestionType } from '../../table/models/table.models';
import { QuizQuestionComponent } from '../../../../routes/courses/assignments/quiz-question/quiz-question.component';
import { DEFAULT_TIME_LIMIT } from '../../../contsants/base.constants';
import { finalize } from 'rxjs';
import { AssignmentService } from '../../../../routes/courses/assignments/assignment.service';
import { AssignmentType } from '../../../enums/assignment-type';
import { futureDateValidator } from '../../../../routes/auth/shared/validators/laterDate.validator';
interface QuizFormInterface {
  title: FormControl<string>;
  maxPoints: FormControl<number>;
  questions: FormArray<FormGroup>;
  timeLimitMinutes: FormControl<number>;
  dueDate: FormControl<Date>;
}
@Component({
  selector: 'app-create-quiz-builder',
  standalone: true,
  imports: [
    PaInputComponent,
    FormsModule,
    ReactiveFormsModule,
    MatMenuModule,
    QuizQuestionComponent,
    LucideChevronDown,
    LucideX,
  ],
  templateUrl: './create-quiz-builder.component.html',
  styleUrl: './create-quiz-builder.component.scss',
})
export class CreateQuizBuilderComponent
  extends BaseModalComponent<{ sectionId: number }>
  implements OnInit
{
  ngOnInit(): void {
    this.initForm();
    this.setupPointsCalculation();
  }
  public quizForm!: FormGroup;
  private fb = inject(FormBuilder);
  private assignmentService = inject(AssignmentService);
  private modalService = inject(ModalService);
  public isLoading = signal<boolean>(false);
  public buttonLabel = computed(() => {
    return this.selectedType() === QuestionType.SingleChoice
      ? `Створити ${this.buttonLabelNames.singleChoice}`
      : `Створити ${this.buttonLabelNames.matchingChoice}`;
  });
  public readonly buttonLabelNames = {
    singleChoice: 'звичайне питання',
    matchingChoice: 'питання-відповідність',
  };

  public readonly QuestionType = QuestionType;
  private selectedType = signal<QuestionType>(QuestionType.SingleChoice);

  private initForm() {
    this.quizForm = this.fb.nonNullable.group<QuizFormInterface>({
      title: this.fb.nonNullable.control('', [Validators.required]),
      maxPoints: this.fb.nonNullable.control(0, [Validators.required]),
      questions: this.fb.array<FormGroup>(
        [],
        [Validators.required, Validators.minLength(1)],
      ),
      timeLimitMinutes: this.fb.nonNullable.control(DEFAULT_TIME_LIMIT, [
        Validators.required,
      ]),
      dueDate: this.fb.nonNullable.control(new Date(), [
        Validators.required,
        futureDateValidator(),
      ]),
    });
  }
  get questions() {
    return this.quizForm.get('questions') as FormArray;
  }
  addQuestion() {
    const type = this.selectedType();

    const questionGroup = this.fb.group({
      text: ['', Validators.required],
      points: [0, [Validators.required, Validators.min(1)]],
      type: [type],
      feedback: [''],
      choiceInfo:
        type === QuestionType.SingleChoice
          ? this.fb.group({
              options: this.fb.array([
                this.createOption(),
                this.createOption(),
              ]),
            })
          : null,
      matchingInfo:
        type === QuestionType.Matching
          ? this.fb.group({
              pairs: this.fb.array([this.createPair()]),
            })
          : null,
    });
    questionGroup.get('points')!.valueChanges.subscribe(() => {
      this.redistributePoints(questionGroup);
    });
    this.questions.push(questionGroup);
    this.distributePointsEvenly();
  }

  private createOption() {
    return this.fb.group({
      text: ['', Validators.required],
      isCorrect: [false],
    });
  }

  private createPair() {
    return this.fb.group({
      leftSide: ['', Validators.required],
      rightSide: ['', Validators.required],
    });
  }

  removeQuestion(index: number) {
    this.questions.removeAt(index);
  }

  private setupPointsCalculation() {
    this.quizForm.get('maxPoints')?.valueChanges.subscribe(() => {
      this.distributePointsEvenly();
    });
  }

  asFormGroup(control: any): FormGroup {
    return control as FormGroup;
  }

  onSubmit() {
    if (this.quizForm.invalid) {
      this.quizForm.markAllAsTouched();
      return;
    }

    const formValue = this.quizForm.getRawValue();

    const createQuizDto = {
      title: formValue.title,
      description: '',
      maxPoints: formValue.maxPoints,
      sectionId: this.data.sectionId,
      assignmentType: AssignmentType.Quiz,
      quizInfo: {
        questions: formValue.questions.map((q: any) => ({
          text: q.text,
          points: q.points,
          type: q.type,
          feedback: q.feedback || '',
          choiceInfo:
            q.type === QuestionType.SingleChoice ? q.choiceInfo : null,
          matchingInfo:
            q.type === QuestionType.Matching ? q.matchingInfo : null,
          attachments: [],
        })),
        timeLimitMinutes: formValue.timeLimitMinutes,
        shuffleQuestions: true,
      },

      attachments: [],
      startDate: new Date(),
      dueDate: formValue.dueDate,
    };

    this.isLoading.set(true);

    this.assignmentService
      .createQuiz(createQuizDto)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          this.close(response.data);
        },
        error: (err) => {
          console.error('Failed to create the quiz:', err);
        },
      });
  }

  private distributePointsEvenly() {
    const count = this.questions.length;
    if (count === 0) return;

    const maxPoints = this.quizForm.get('maxPoints')!.value;
    const perQuestion = +(maxPoints / count).toFixed(2);
    const remainder = +(maxPoints - perQuestion * (count - 1)).toFixed(2);

    this.questions.controls.forEach((ctrl, i) => {
      ctrl.get('points')!.setValue(i === count - 1 ? remainder : perQuestion, {
        emitEvent: false,
      });
    });
  }

  selectType(questionType: QuestionType) {
    this.selectedType.set(questionType);
  }

  private redistributePoints(changedGroup: FormGroup) {
    const count = this.questions.length;
    if (count <= 1) return;

    const changedValue = +changedGroup.get('points')!.value || 0;
    const otherControls = this.questions.controls.filter(
      (c) => c !== changedGroup,
    );
    const otherSum = +otherControls
      .reduce((sum, c) => sum + (c.get('points')?.value || 0), 0)
      .toFixed(2);

    const newMax = +(changedValue + otherSum).toFixed(2);

    this.quizForm.get('maxPoints')!.setValue(newMax, { emitEvent: false });

    const remaining = +(newMax - changedValue).toFixed(2);
    const perOther = +(remaining / otherControls.length).toFixed(2);
    const lastRemainder = +(
      remaining -
      perOther * (otherControls.length - 1)
    ).toFixed(2);

    otherControls.forEach((ctrl, i) => {
      ctrl
        .get('points')!
        .setValue(i === otherControls.length - 1 ? lastRemainder : perOther, {
          emitEvent: false,
        });
    });
  }
}
