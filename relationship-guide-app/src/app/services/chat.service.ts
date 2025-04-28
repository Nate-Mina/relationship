import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private readonly ollamaUrl = 'http://ollama:11434/api/chat';
  private readonly generateUrl = 'http://ollama:11434/api/generate';

  constructor(private http: HttpClient) { }

  sendMessage(prompt: string): Observable<any> {
    const payload = {
      model: "llama3.2",
      prompt: `You are a relationship guide. Keep your advice concise and helpful. User prompt: ${prompt}`,
      stream: false
    };
    return this.http.post<any>(this.ollamaUrl, payload);
  }

  generateResponse(prompt: string): Observable<any> {
    const payload = {
      model: "llama3.2",
      prompt: `Relationship advice context: ${prompt}`,
      stream: false
    };
    return this.http.post<any>(this.generateUrl, payload);
  }
}
