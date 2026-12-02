import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/**
 * Botón para alternar la visibilidad de un campo de contraseña.
 * Se ubica dentro de un contenedor con la clase global `.password-field`.
 */
@Component({
  selector: 'app-password-toggle',
  template: `
    <button
      type="button"
      class="password-toggle"
      (click)="toggle.emit()"
      [attr.aria-label]="visible() ? 'Ocultar contraseña' : 'Mostrar contraseña'"
      [attr.aria-pressed]="visible()"
      [title]="visible() ? 'Ocultar contraseña' : 'Mostrar contraseña'"
    >
      @if (visible()) {
        <svg viewBox="0 0 24 24" aria-hidden="true" focusable="false">
          <path d="M3 3l18 18" />
          <path d="M10.6 10.6a2 2 0 0 0 2.8 2.8" />
          <path d="M9.9 5.2A10.9 10.9 0 0 1 12 5c6.5 0 10 7 10 7a17.8 17.8 0 0 1-3.2 4.1" />
          <path d="M6.6 6.6C3.6 8.5 2 12 2 12a18.4 18.4 0 0 0 5.1 5.4A10.4 10.4 0 0 0 12 19c1 0 2-.2 2.9-.5" />
        </svg>
      } @else {
        <svg viewBox="0 0 24 24" aria-hidden="true" focusable="false">
          <path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z" />
          <circle cx="12" cy="12" r="3" />
        </svg>
      }
    </button>
  `,
  styles: [
    `
      :host {
        position: absolute;
        top: 50%;
        right: 4px;
        transform: translateY(-50%);
        display: flex;
      }

      .password-toggle {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 40px;
        height: 40px;
        border: 0;
        border-radius: 9px;
        background: transparent;
        color: var(--muted);
        cursor: pointer;
      }

      .password-toggle:hover {
        color: var(--text);
        background: var(--surface-soft);
      }

      .password-toggle:focus-visible {
        outline: 2px solid var(--primary);
        outline-offset: 1px;
      }

      svg {
        width: 20px;
        height: 20px;
        fill: none;
        stroke: currentColor;
        stroke-width: 2;
        stroke-linecap: round;
        stroke-linejoin: round;
      }
    `,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PasswordToggle {
  readonly visible = input(false);
  readonly toggle = output<void>();
}
