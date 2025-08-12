import { Component, OnInit } from '@angular/core';
import { MaterialModel } from '../../material.model';
import { Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { User } from '../../services/user';
import { UserRegisterModel } from '../../_model/user_model'
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-register',
  imports: [
    MaterialModel, 
    RouterLink, 
    ReactiveFormsModule
  ],
  standalone: true,
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register implements OnInit {

  fBuilder!: FormGroup;
  _response!: any;

  constructor(private fb: FormBuilder,
    private userService: User,
    private tostr: ToastrService,
    private router: Router) {
  }

  ngOnInit(): void {
    this.fBuilder = this.fb.group({
      username: this.fb.control('', Validators.compose([Validators.required, Validators.maxLength(10)])),
      name: this.fb.control('', Validators.required),
      password: this.fb.control('', Validators.required),
      confimPassword: this.fb.control('', Validators.required),
      phone: this.fb.control('', Validators.required),
      email: this.fb.control('', Validators.required),
    })
  }

  registerUser() {
    if(this.fBuilder.valid){
      let optionData: UserRegisterModel = {
        email: this.fBuilder.value.email as string,
        name: this.fBuilder.value.email as string,
        password: this.fBuilder.value.password as string,
        phone: this.fBuilder.value.phone as string,
        username: this.fBuilder.value.username as string
      }

      this.userService.register(optionData).subscribe({
        next: data => {
          this._response = data;
          if (this._response.result === "pass") {
            this.tostr.success(`Need to validate OTP`, `Please Validate OTP now`);
            this.router.navigateByUrl('/confirmOtp');
          } else {
            this.tostr.error(`Registration failed`, `Failed to register`);
          }
        },
        error: (error) => console.log(error)
      });

      console.log(this.fBuilder.value.username);
      console.log("Here we are inside if");
    }
    console.log('We are out of if');
  }

}
