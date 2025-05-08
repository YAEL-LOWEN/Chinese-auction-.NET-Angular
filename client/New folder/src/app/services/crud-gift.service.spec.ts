import { TestBed } from '@angular/core/testing';

import { CrudGiftService } from './crud-gift.service';

describe('CrudGiftService', () => {
  let service: CrudGiftService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CrudGiftService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
