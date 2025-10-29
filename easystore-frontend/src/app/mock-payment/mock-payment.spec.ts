import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MockPayment } from './mock-payment';

describe('MockPayment', () => {
  let component: MockPayment;
  let fixture: ComponentFixture<MockPayment>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MockPayment]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MockPayment);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
