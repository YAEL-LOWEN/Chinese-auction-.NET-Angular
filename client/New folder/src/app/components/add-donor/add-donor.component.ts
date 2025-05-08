import { Component, inject } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DonorService } from '../../services/Donor/donor.service';
import { MessageService } from 'primeng/api';
import { Donor } from '../../models/donor.model';


export function PhoneNumberValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const validPhonePattern = /^[0-9]{10}$/;
    if (control.value && !validPhonePattern.test(control.value)) {
      return { invalidPhone: true };
    }
    return null;
  };
}
@Component({
  selector: 'app-add-donor',
  templateUrl: './add-donor.component.html',
  styleUrl: './add-donor.component.css'



})
export class AddDonorComponent {
  router: Router = inject(Router);
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  frmDonor: FormGroup;
  DonorServ: DonorService = inject(DonorService);

  showDialogAdd: boolean = false


  constructor(private messageService: MessageService) {
    this.frmDonor = new FormGroup({
      fullName: new FormControl('', [Validators.required]),
      email: new FormControl('', [Validators.email]),
      numberID: new FormControl('', [
        Validators.required,
        Validators.pattern(/^[0-9]{9}$/) // 9 digits for ID number
      ]),
      phoneNumber: new FormControl('', [PhoneNumberValidator()])
    });
  }


  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
  }
  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }

  save() {

    let donor: Donor = new Donor();
    donor.fullName = this.frmDonor.controls['fullName'].value;
    donor.numberID = this.frmDonor.controls['numberID'].value;
    donor.email = this.frmDonor.controls['email'].value;
    donor.phoneNumber = this.frmDonor.controls['phoneNumber'].value;
    this.DonorServ.add(donor).subscribe({
      next: (data) => {
        this.showDialogAdd = data

        if (this.showDialogAdd == true) {


          this.showSuccess()
        }
        else {

          this.showError()
        }
        setTimeout(() => {
          this.router.navigateByUrl('Donors');
        }, 1500)
      },
      error: (error) => {
        if (error.status === 401 || error.status === 403) {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'יש להכנס כמנהל' });
        }
      }
    });
  }

  cancel() {

    this.router.navigateByUrl('Donors');
  }

}
