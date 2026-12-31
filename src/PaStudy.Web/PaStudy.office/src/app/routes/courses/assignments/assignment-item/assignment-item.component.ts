import { Component, input } from '@angular/core';
import { SectionAssignment } from '../models/section';
import { AssignmentType } from '../../../../shared/enums/assignment-type';

@Component({
  selector: 'app-assignment-item',
  templateUrl: './assignment-item.component.html',
  styleUrl: './assignment-item.component.scss',
  standalone: false,
})
export class AssignmentItemComponent {
  public assignment = input.required<SectionAssignment | null>();
  public readonly AssignmentType = AssignmentType;
}
