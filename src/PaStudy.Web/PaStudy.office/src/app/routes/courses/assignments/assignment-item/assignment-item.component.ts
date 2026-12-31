import { Component, input } from '@angular/core';
import { Assignment } from '../models/assignment-item';
import { AssignmentType } from '../../../../shared/enums/assignment-type';

@Component({
  selector: 'app-assignment-item',
  templateUrl: './assignment-item.component.html',
  styleUrl: './assignment-item.component.scss',
  standalone: false,
})
export class AssignmentItemComponent {
  public assignment = input.required<Assignment | null>();
  public readonly AssignmentType = AssignmentType;
}
