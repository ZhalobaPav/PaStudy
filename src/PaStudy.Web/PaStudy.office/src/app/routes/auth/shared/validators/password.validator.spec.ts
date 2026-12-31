import { FormControl } from '@angular/forms';
import { customPasswordValidator } from './password.validator';

describe('customPasswordValidator', () => {
  const validate = (password: string) =>
    customPasswordValidator()(new FormControl(password));

  it('accepts a password with upper case, lower case and a digit', () => {
    expect(validate('Abcdef12')).toBeNull();
  });

  it('rejects a password without a digit', () => {
    expect(validate('Abcdefgh')).toEqual({ passwordStrength: true });
  });
});
