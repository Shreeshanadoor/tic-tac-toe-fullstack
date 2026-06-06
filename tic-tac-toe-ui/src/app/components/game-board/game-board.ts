import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GameService } from '../../services/game';

@Component({
  selector: 'app-game-board',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './game-board.html',
  styleUrl: './game-board.css'
})
export class GameBoardComponent implements OnInit {

  game: any;
  scoreboard: any;

  constructor(private service: GameService) {}

  ngOnInit(): void {
    this.newGame(0);
    this.loadScoreboard();
  }

  newGame(mode: number) {
    this.service.createGame(mode)
      .subscribe((res: any) => {
        this.game = res;
      });
  }

  move(row: number, col: number) {
    this.service.move(this.game.id, row, col)
      .subscribe((res: any) => {
        this.game = res;
        this.loadScoreboard();
      });
  }

  undo() {
    this.service.undo(this.game.id)
      .subscribe((res: any) => {
        this.game = res;
      });
  }

  reset() {
    this.service.reset(this.game.id)
      .subscribe((res: any) => {
        this.game = res;
      });
  }

  loadScoreboard() {
  this.service.scoreboard()
    .subscribe((res: any) => {
      this.scoreboard = res;
    });
  }

  resetScoreboard() {
    this.service.resetScoreboard()
      .subscribe(() => {
        this.loadScoreboard();
      });
  }

  isWinningCell(row: number, col: number): boolean {

    if (!this.game?.winningCells)
      return false;

    return this.game.winningCells.some(
      (cell: number[]) =>
        cell[0] === row && cell[1] === col
    );
  }
}