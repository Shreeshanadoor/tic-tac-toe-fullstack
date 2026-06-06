import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class GameService {

  api = 'http://localhost:5260/api';

  constructor(private http: HttpClient) {}

  createGame(mode: number) {
    return this.http.post(`${this.api}/games?mode=${mode}`, {});
  }

  move(id: string, row: number, column: number) {
    return this.http.post(`${this.api}/games/${id}/moves`, {
      row,
      column
    });
  }

  undo(id: string) {
    return this.http.post(`${this.api}/games/${id}/undo`, {});
  }

  reset(id: string) {
    return this.http.post(`${this.api}/games/${id}/reset`, {});
  }

  scoreboard() {
    return this.http.get(`${this.api}/scoreboard`);
  }

    resetScoreboard() {
    return this.http.post(`${this.api}/scoreboard/reset`, {});
    }
}