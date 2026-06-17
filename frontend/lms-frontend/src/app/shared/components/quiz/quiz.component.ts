import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

export interface QuizQuestion {
  id: string;
  text: string;
  options: string[];
  correctIndex: number;
}

@Component({
  selector: 'app-quiz',
  standalone: true,
  imports: [CommonModule],
  template: `
    @for (q of questions; track q.id; let i = $index) {
      <div class="question">
        <p>{{ i + 1 }}. {{ q.text }}</p>
        @for (opt of q.options; track opt; let j = $index) {
          <label>
            <input type="radio" [name]="'q'+i" (change)="select(i, j)" />
            {{ opt }}
          </label>
        }
      </div>
    }
    <button (click)="submit()">Submit</button>
  `
})
export class QuizComponent {
  @Input() questions: QuizQuestion[] = [];
  @Output() submitted = new EventEmitter<number[]>();
  private answers: number[] = [];

  select(qIdx: number, aIdx: number) { this.answers[qIdx] = aIdx; }
  submit() { this.submitted.emit(this.answers); }
}
