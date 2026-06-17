import { Component } from '@angular/core';

@Component({
  selector: 'app-live-class',
  standalone: true,
  template: `
    <h2>Live Class</h2>
    <div id="jitsi-container">
      <!-- Jitsi Meet iFrame API will render here -->
    </div>
  `
})
export class LiveClassComponent {}
