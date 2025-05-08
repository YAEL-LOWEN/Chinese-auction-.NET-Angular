import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Register } from '../../models/register';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  visible: boolean = true;
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  authService: AuthService = inject(AuthService);
  register:Register=new Register()
  value!: string;
  constructor(private messageService: MessageService) { }
  isNameInvalid: boolean = false;
  isPhoneNumberInvalid: boolean = false;
  isEmailInvalid: boolean = false;
  isPasswordInvalid: boolean = false;
  validateName() {
    this.isNameInvalid = this.register.name.trim() === '';
  }

  // Function to validate Phone Number (should be 10 digits)
  validatePhoneNumber() {
    const phonePattern = /^[0-9]{10}$/;
    this.isPhoneNumberInvalid = !phonePattern.test(this.register.phoneNumber);
  }

  // Function to validate Email (correct format)
  validateEmail() {
    const emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    this.isEmailInvalid = !emailPattern.test(this.register.email);
  }

  // Function to validate Password (at least 6 characters)
  validatePassword() {
    this.isPasswordInvalid = this.register.password.length < 8;
  }

  // Function to check if the form is invalid
  isFormInvalid() {
    return this.isNameInvalid || this.isPhoneNumberInvalid || this.isEmailInvalid || this.isPasswordInvalid;
  }
  closeDialog() {
   
  this.router.navigateByUrl('Gifts');
   
}

showSuccess() {
  this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
}
showError() {
  this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
}

SignIn() {
  this.validateName();
  this.validatePhoneNumber();
  this.validateEmail();
  this.validatePassword();
  this.authService.register(this.register).subscribe({
    next: (data) => {
      console.log("suc");
     this.showSuccess()
    this.router.navigateByUrl('Login');
        
    },
    error: (error) => {
      console.log("eror");
      if(error.status!=200)
      this.showError()
    }, });
}
 
}
