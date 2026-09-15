@extends('layouts.app')

@section('content')
    <div class="container_fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col p-4">
                        <h1 class="display-6 mb-3"><i class="bi bi-journal-medical"></i> Change Password</h1>
                        
                        {{-- <nav aria-label="breadcrumb">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="{{route('dashboard')}}">Home</a></li>
                                <li class="breadcrumb-item active" aria-current="page">Change Password</li>
                            </ol> --}}

                            {{-- Success Message --}} 
                            @if(session('status')) 
                            <div class="alert alert-success"> {{ session('status') }} </div> 
                            @endif 
                            {{-- Error Message --}} 
                            @if(session('error')) 
                            <div class="alert alert-danger"> {{ session('error') }} </div> 
                            @endif 
                            {{-- Validation Errors --}} 
                            @if ($errors->any()) 
                            <div class="alert alert-danger"> <ul class="mb-0"> 
                                @foreach ($errors->all() as $error) <li>{{ $error }}</li>
                                 @endforeach </ul> 
                                </div> 
                                 @endif
                        <div class=" bg-white-10 col-12 col-md-6 border p-3 shadow-sm">
                            <form action="{{route('password.update')}}" method="POST">
                                @csrf
                            <div class="mb-3">
                            <label class="form-label">Old Password</label>
                            <div class="input-group">
                                <input class="form-control" id="old_password" name="old_password" type="password" placeholder="Old password">
                                <span class="input-group-text" onclick="togglePassword('old_password', this)" style="cursor:pointer;">
                                    <i class="bi bi-eye"></i>
                                </span>
                            </div>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">New Password</label>
                            <div class="input-group">
                                <input class="form-control" id="new_password" name="new_password" type="password" placeholder="New password">
                                <span class="input-group-text" onclick="togglePassword('new_password', this)" style="cursor:pointer;">
                                    <i class="bi bi-eye"></i>
                                </span>
                            </div>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Confirm New Password</label>
                            <div class="input-group">
                                <input class="form-control" id="confirm_password" name="new_password_confirmation" type="password" placeholder="Confirm new password">
                                <span class="input-group-text" onclick="togglePassword('confirm_password', this)" style="cursor:pointer;">
                                    <i class="bi bi-eye"></i>
                                </span>
                            </div>
                        </div>
                                <button type="submit" class="btn btn-outline-primary"><i class="bi bi-check2"></i>
                                    Save</button>
                            </form>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
    {{-- Show / Hide Password Script --}}

<script>
    function togglePassword(inputId, el) {
        const input = document.getElementById(inputId);
        const icon = el.querySelector('i');

        if (input.type === "password") {
            input.type = "text";
            icon.classList.remove("bi-eye-slash");
            icon.classList.add("bi-eye");
        } else {
            input.type = "password";
            icon.classList.remove("bi-eye");
            icon.classList.add("bi-eye-slash");
        }
    }
</script>

@endsection