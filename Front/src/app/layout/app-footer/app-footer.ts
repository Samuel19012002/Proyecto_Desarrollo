import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  template: `<footer>Proyecto integrador <span>·</span> DAWA <span>·</span> Primer parcial</footer>`,
  styles: `
    footer {
      border-top: 1px solid var(--color-border-subtle);
      color: var(--color-text-muted);
      font-family: var(--font-mono);
      font-size: 0.78rem;
      letter-spacing: 0.1em;
      margin: 0 auto;
      max-width: var(--content-width);
      padding: 1.1rem 1.5rem 1.5rem;
      text-transform: uppercase;
      width: 100%;
    }
    span { color: var(--color-primary); }
  `,
})
export class AppFooter {}
