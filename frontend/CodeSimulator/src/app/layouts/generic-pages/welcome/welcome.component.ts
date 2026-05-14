import { Component } from '@angular/core';

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styles: [`
    .welcome-container {
      position: relative;
      width: 100%;
      height: 100vh;
      background: linear-gradient(135deg, #22223F 0%, #303147 100%);
      display: flex;
      align-items: center;
      justify-content: center;
      overflow: hidden;
    }

    .welcome-container::before {
      content: "";
      position: absolute;
      width: 150%;
      height: 150%;
      background: radial-gradient(circle at top left, rgba(255,255,255,0.07), transparent 70%);
      transform: rotate(45deg);
    }

    .welcome-card {
      position: relative;
      text-align: center;
      padding: 2.5rem 3rem;
      background: rgba(255, 255, 255, 0.06);
      border-radius: 1rem;
      backdrop-filter: blur(8px);
      box-shadow: 0 6px 20px rgba(0,0,0,0.4);
    }

    .welcome-title {
      font-size: 3.5rem;
      color: #FFFFFF;
      margin: 0 0 1rem;
    }

    .welcome-subtitle {
      font-size: 1.25rem;
      color: #E0E7FF;
      margin-bottom: 2rem;
    }  
  `]
})
export class WelcomeComponent {

}
