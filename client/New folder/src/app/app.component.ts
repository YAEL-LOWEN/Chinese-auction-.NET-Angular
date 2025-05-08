import {  Component } from '@angular/core';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
import { MenuItem, MessageService } from 'primeng/api';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'client';
 
  items: MenuItem[] | undefined;
   token$:string=""
   userRole: string = '';
  decoded:any
  constructor(private router: Router,private messageService: MessageService) {}
  ngOnInit() {
    this.initializeMenu();
  }
  

  
      
  initializeMenu() {
    this.token$ = localStorage.getItem('token:') || '';
    if (this.token$) {
      this.decoded = jwtDecode(this.token$);
      this.userRole = this.decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
    }
    if (this.token$ === '') {
      this.userRole = '';
    }
  
    this.items = [
      { label: 'Logout', icon: 'pi pi-sign-out', routerLink: '/Logout', command: () => this.logout() },
      { label: 'Register', icon: 'pi pi-user-plus', routerLink: '/Register' },
      { label: 'Login', icon: 'pi pi-user', routerLink: '/Login' }
    ];
  
    if (this.userRole === 'Admin') {
      this.items.push(
        { label: 'Donors', icon: 'pi pi-star', routerLink: '/Donors'
        },
        { label: 'Gifts', icon: 'pi pi-gift', routerLink: '/Gifts'
        }
      );
    }
  
    if (this.userRole === 'User') {
      this.items.push(
        { label: 'Gifts', icon: 'pi pi-gift', routerLink: '/Products' }
      );
    }
  }
 
  onLogin() {  
   
    this.initializeMenu();  // עדכון התפריט לאחר התחברות
  }
  logout() {

   
    localStorage.removeItem('token:');  
     
    this.initializeMenu()
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'You got out safely' })
    

    setTimeout(() => {
    this.router.navigate(['/Login']);  
}, 1000)

}
    
  
isCurrentPage(url: string): boolean {
  return this.router.url === url;
}
 
  
}
