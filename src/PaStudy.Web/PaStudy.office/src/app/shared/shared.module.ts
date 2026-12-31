import { NgModule } from '@angular/core';
import { TypedTemplateDirective } from './directives/typed-template-directive';
import { UserNamePipe } from './pipes/user-name.pipe';
import { DatePipe } from '@angular/common';

@NgModule({
  declarations: [],
  imports: [TypedTemplateDirective, UserNamePipe, DatePipe],
  exports: [TypedTemplateDirective, UserNamePipe, DatePipe],
})
export class SharedModule {}
