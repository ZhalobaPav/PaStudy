import { Directive, Input, TemplateRef } from '@angular/core';

@Directive({
  selector: '[typedTemplate]',
  exportAs: 'typedTemplate',
  standalone: true,
})
export class TypedTemplateDirective<T extends Record<string, any>> {
  @Input('typedTemplate') context!: T;

  constructor(public templateRef: TemplateRef<T>) {}

  static ngTemplateContextGuard<T extends Record<string, any>>(
    directive: TypedTemplateDirective<T>,
    context: unknown,
  ): context is T {
    return true;
  }
}
