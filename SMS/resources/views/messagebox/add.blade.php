@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10">

            <div class="d-flex justify-content-between align-items-center my-3 px-3">

                <p class="fw-bold mb-0" style="font-size:20px;">
                    Add MessageBox
                </p>

            </div>

            <div class="row pt-2 mx-auto">

                <div class="col-lg-6 ps-4">

                    @include('session-messages')

                    @if ($errors->any())
                        <div class="alert alert-danger">
                            <ul class="mb-0">
                                @foreach ($errors->all() as $error)
                                    <li>{{ $error }}</li>
                                @endforeach
                            </ul>
                        </div>
                    @endif

                    <div class="p-3 border bg-white shadow-sm">

                        <form action="{{ route('messagebox.store') }}"
                              method="POST"
                              enctype="multipart/form-data"
                              onsubmit="return confirmSubmit()">

                            @csrf

                            {{-- TYPE --}}
                            <div class="mb-3">
                                <label class="form-label">Message Type</label>

                                <select name="receiver_type"
                                        id="receiver_type"
                                        class="form-control">

                                    <option value="General">General</option>
                                    <option value="SpecificTeacher">Specific Teacher</option>
                                    <option value="SchoolFeesPayment">School Fees Payment</option>
                                    <option value="LeaveRequest">Leave Request</option>

                                </select>
                            </div>

                            {{-- TEACHER --}}
                            <div class="mb-3 d-none" id="teacher_div">

                                <label class="form-label">Select Teacher</label>

                                <select name="receiver_id"
                                        id="receiver_id"
                                        class="form-control">

                                    <option value="">-- Select Teacher --</option>

                                    @foreach($teachers as $t)
                                        <option value="{{ $t->id }}">
                                            {{ $t->first_name }} {{ $t->last_name }}
                                        </option>
                                    @endforeach

                                </select>
                            </div>

                            {{-- SUBJECT --}}
                            <div class="mb-3">
                                <label class="form-label">Subject</label>
                                <input type="text"
                                       name="subject"
                                       class="form-control"
                                       value="{{ old('subject') }}">
                            </div>

                            {{-- MESSAGE --}}
                            <div class="mb-3">
                                <label class="form-label">Message</label>
                                <textarea name="message"
                                          class="form-control"
                                          rows="4">{{ old('message') }}</textarea>
                            </div>

                            {{-- PAYMENT --}}
                            <div class="mb-3 d-none" id="payment_div">
                                <label class="form-label">Upload Payment Slip</label>
                                <input type="file"
                                       name="payment_img"
                                       class="form-control">
                            </div>

                            {{-- LEAVE REQUEST --}}
                            <div id="leave_div" class="d-none">

                                {{-- REQUEST DATE (FIXED FORMAT) --}}
                                <div class="mb-3">
                                    <label class="form-label">Requested Date</label>

                                    <input type="text"
                                           name="requested_date"
                                           id="requested_date"
                                           class="form-control"
                                           placeholder="dd/mm/yyyy"
                                           autocomplete="off"
                                           value="{{ old('requested_date', now()->format('d/m/Y')) }}">
                                </div>

                                {{-- REQUEST TYPE --}}
                                <div class="mb-3">
                                    <label class="form-label">Leave Type</label>

                                    <select name="requested_status"
                                            class="form-control">

                                        <option value="FullDay">Full Day</option>
                                        <option value="HalfDay">Half Day</option>

                                    </select>
                                </div>

                            </div>

                            <button type="submit" class="btn btn-primary">
                                Send
                            </button>

                            <a href="{{ route('messagebox.index') }}"
                               class="btn btn-secondary">
                                Back
                            </a>

                        </form>

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>

{{-- SCRIPTS --}}
<script>

function toggleFields()
{
    let type = document.getElementById('receiver_type').value;

    document.getElementById('teacher_div').classList.add('d-none');
    document.getElementById('payment_div').classList.add('d-none');
    document.getElementById('leave_div').classList.add('d-none');

    let receiver = document.getElementById('receiver_id');

    if (type === 'SpecificTeacher') {
        document.getElementById('teacher_div').classList.remove('d-none');
    }

    if (type === 'SchoolFeesPayment') {
        document.getElementById('payment_div').classList.remove('d-none');
        receiver.value = '';
    }

    if (type === 'LeaveRequest') {
        document.getElementById('leave_div').classList.remove('d-none');
        receiver.value = '';
    }

    if (type === 'General') {
        receiver.value = '';
    }
}

document.addEventListener('DOMContentLoaded', function () {

    toggleFields();

    document.getElementById('receiver_type')
        .addEventListener('change', toggleFields);

    // Flatpickr DATE FORMAT FIX
    flatpickr("#requested_date", {
        dateFormat: "d/m/Y",
        allowInput: true
    });

});

function confirmSubmit()
{
    return confirm("Are you sure want to send ?");
}

</script>

@endsection