import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Lesson } from '../../../core/models/models';

@Component({
  selector: 'app-course-player',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="player-layout">
      <div class="video-area">
        <!-- video.js player will be initialized here -->
        <div id="video-container"></div>
      </div>
      <aside class="lesson-list">
        <h3>Lessons</h3>
        <!-- lessons list placeholder -->
      </aside>
    </div>
  `
})
export class CoursePlayerComponent implements OnInit {
  lessonId = '';

  constructor(private route: ActivatedRoute) {}

  ngOnInit() {
    this.lessonId = this.route.snapshot.paramMap.get('lessonId') ?? '';
  }
}
