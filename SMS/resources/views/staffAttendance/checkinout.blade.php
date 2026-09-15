@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col mt-3">

            <p class="fw-bold fs-4">
                @lang('localizationkeys.TakeStaffAttendance')
            </p>

            {{-- SUCCESS MESSAGE --}}
            @if(session('success'))
                <div class="alert alert-success">
                    {{ session('success') }}
                </div>
            @endif

            {{-- ERROR MESSAGE --}}
            @if(session('error'))
                <div class="alert alert-danger">
                    {{ session('error') }}
                </div>
            @endif

            {{-- BUTTON --}}
            @if(!$attendance)

                {{-- CHECK IN --}}
                <button id="checkInBtn" class="btn btn-primary">
                    <i class="bi bi-box-arrow-in-right"></i>
                    Check In
                </button>

                <form id="attendanceForm"
                      method="POST"
                      action="{{ route('staffattendance.checkin') }}">
                    @csrf

                    <input type="hidden" name="latitude" id="latitude">
                    <input type="hidden" name="longitude" id="longitude">
                </form>

            @elseif($attendance && !$attendance->check_out_time)

                {{-- CHECK OUT --}}
                <button id="checkOutBtn" class="btn btn-danger">
                    <i class="bi bi-box-arrow-right"></i>
                    Check Out
                </button>

                <form id="checkoutForm"
                      method="POST"
                      action="{{ route('staffattendance.checkout') }}">
                    @csrf

                    <input type="hidden" name="latitude" id="checkout_latitude">
                    <input type="hidden" name="longitude" id="checkout_longitude">
                </form>

            @else

                {{-- COMPLETED --}}
                <button class="btn btn-success" disabled>
                    Attendance Completed
                </button>

            @endif

        </div>
    </div>
</div>

<script>

    // CHECK IN
    const checkInBtn = document.getElementById('checkInBtn');
    //console.log("checkIn btn =>" + checkInBtn);

    if (checkInBtn) {

        checkInBtn.addEventListener('click', function () {

            if (navigator.geolocation) {

                navigator.geolocation.getCurrentPosition(function(position) {

                    document.getElementById('latitude').value =
                        position.coords.latitude;

                    document.getElementById('longitude').value =
                        position.coords.longitude;

                    document.getElementById('attendanceForm').submit();

                }, function(error) {

                    alert('GPS permission denied.');

                });

            } else {

                alert('Geolocation not supported.');

            }

        });

    }

    // CHECK OUT
    const checkOutBtn = document.getElementById('checkOutBtn');

    if (checkOutBtn) {

        checkOutBtn.addEventListener('click', function () {

            if (navigator.geolocation) {

                navigator.geolocation.getCurrentPosition(function(position) {

                    document.getElementById('checkout_latitude').value =
                        position.coords.latitude;

                    document.getElementById('checkout_longitude').value =
                        position.coords.longitude;

                    document.getElementById('checkoutForm').submit();

                }, function(error) {

                    alert('GPS permission denied.');

                });

            } else {

                alert('Geolocation not supported.');

            }

        });

    }

</script>

@endsection