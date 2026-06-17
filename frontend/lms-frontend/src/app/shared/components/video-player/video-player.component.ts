import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-video-player',
  standalone: true,
  template: `<video #videoEl class="video-js vjs-default-skin" controls></video>`
})
export class VideoPlayerComponent {
  @Input() src = '';
  // video.js initialization goes here in ngAfterViewInit
}
