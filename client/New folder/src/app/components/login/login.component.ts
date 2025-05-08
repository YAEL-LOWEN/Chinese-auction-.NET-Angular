import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Login } from '../../models/login.model';
import { MessageService } from 'primeng/api';
import { jwtDecode } from "jwt-decode";
import { AppComponent } from '../../app.component';
@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  constructor(private messageService: MessageService,private appComponent: AppComponent) { }
  visible: boolean = true;
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  authService: AuthService = inject(AuthService);
  login:Login=new Login()
  token$:string=""
  userRole:any
  decoded:any
   visibleInvalid: boolean = true;
  isEmailInvalid: boolean = false;
  isPasswordInvalid: boolean = false;
  validateEmail() {
    const emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    this.isEmailInvalid = !emailPattern.test(this.login.userName);
  }

  // Function to validate password
  validatePassword() {
    this.isPasswordInvalid = this.login.password.length < 8;
  }
  closeDialog() {
     
      
      this.router.navigateByUrl('Gifts');
     
  }

  goRegister(){
    this.router.navigateByUrl('Register');
  }
  
  SignIn() {
    this.validateEmail();
    this.validatePassword();
    // if (this.isEmailInvalid || this.isPasswordInvalid) {
    this.authService.login(this.login).subscribe({
      next: (data) => {
console.log("next");

        this.token$ =data.token
           localStorage.setItem("token:", this.token$) 
           this. decoded = jwtDecode(this.token$ );
           console.log( this. decoded);
           
          this.userRole =this.decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]
        this.appComponent.onLogin();
          if(this.userRole=="Admin")
           { 
           
            
            
          this.router.navigateByUrl('Gifts'); }
        else
        this.router.navigateByUrl('Products'); 
      
      },
      error: (error) => {
        if (error.status === 401) {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Invalid credentials' });
        } 
        
      },
    });
  }
  

}
