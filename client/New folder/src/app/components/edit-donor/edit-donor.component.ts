import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { DonorService } from '../../services/Donor/donor.service';
import { Donor } from '../../models/donor.model';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-edit-donor',
  templateUrl: './edit-donor.component.html',
  styleUrl: './edit-donor.component.css'
})
export class EditDonorComponent {
  activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  srvDonors: DonorService = inject(DonorService);
  currentDonorId: number = -1
  selectedDonor!: Donor
  gift = new Donor();
  router: Router = inject(Router);
  showDialog: boolean = false
  constructor(private messageService: MessageService) { }

  ngOnInit() {


    this.activatedRoute.params.subscribe((params) => {
      if (params['id'] && +params['id'] > 0) {
        this.currentDonorId = +params['id'];

        this.getData();
      }
    });

  }




  getData() {
    var Data = this.srvDonors.getById(this.currentDonorId).subscribe((g: Donor) => this.selectedDonor = g)
  }

  showSuccess() {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Message Content' });
  }

  showError() {
    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Message Content' });
  }

  async save() {

    this.srvDonors.update(this.selectedDonor).subscribe({
      next: (data) => {

        this.showDialog = data
        if (this.showDialog == true) {
          this.showSuccess()
        }
        else {
          this.showError()
        }
        setTimeout(() => {
          this.router.navigateByUrl('Donors');
        }, 1000)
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
