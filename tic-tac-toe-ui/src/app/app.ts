import { Component } from '@angular/core';
import { GameBoardComponent } from './components/game-board/game-board';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [GameBoardComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}