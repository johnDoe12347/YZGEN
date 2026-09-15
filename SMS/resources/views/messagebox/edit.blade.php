@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10">

            <div class="d-flex justify-content-between align-items-center my-3 px-3">

                <p class="fw-bold mb-0"
                   style="font-size:20px;">
                    Edit MessageBox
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

                        <form action="{{ route('messagebox.update', $message->id) }}"
                              method="POST"
                              enctype="multipart/form-data"
                              onsubmit="return confirmSubmit()">

                            @csrf
                            @method('PUT')

                            {{-- TYPE --}}
                            <div class="mb-3">

                                <label class="form-label">
                                    Message Type
                                </label>

                                <select name="receiver_type"
                                        id="receiver_type"
                                        class="form-control">

                                    <option value="General"
                                        {{ old('receiver_type', $message->receiver_type) == 'General' ? 'selected' : '' }}>
                                        General
                                    </option>

                                    <option value="SpecificTeacher"
                                        {{ old('receiver_type', $message->receiver_type) == 'SpecificTeacher' ? 'selected' : '' }}>
                                        Specific Teacher
                                    </option>

                                    <option value="SchoolFeesPayment"
                                        {{ old('receiver_type', $message->receiver_type) == 'SchoolFeesPayment' ? 'selected' : '' }}>
                                        School Fees Payment
                                    </option>

                                    <option value="LeaveRequest"
                                        {{ old('receiver_type', $message->receiver_type) == 'LeaveRequest' ? 'selected' : '' }}>
                                        Leave Request
                                    </option>

                                </select>

                            </div>

                            {{-- TEACHER --}}
                            <div class="mb-3 d-none"
                                 id="teacher_div">

                                <label class="form-label">
                                    Select Teacher
                                </label>

                                <select name="receiver_id"
                                        id="receiver_id"
                                        class="form-control">

                                    <option value="">
                                        -- Select Teacher --
                                    </option>

                                    @foreach($teachers as $t)

                                        <option value="{{ $t->id }}"
                                            {{ old('receiver_id', $message->receiver_id) == $t->id ? 'selected' : '' }}>

                                            {{ $t->first_name }}
                                            {{ $t->last_name }}

                                        </option>

                                    @endforeach

                                </select>

                            </div>

                            {{-- SUBJECT --}}
                            <div class="mb-3">

                                <label class="form-label">
                                    Subject
                                </label>

                                <input type="text"
                                       name="subject"
                                       class="form-control"
                                       value="{{ old('subject', $message->subject) }}">

                            </div>

                            {{-- MESSAGE --}}
                            <div class="mb-3">

                                <label class="form-label">
                                    Message
                                </label>

                                <textarea name="message"
                                          class="form-control"
                                          rows="4">{{ old('message', $message->message) }}</textarea>

                            </div>

                            {{-- PAYMENT IMAGE --}}
                            <div class="mb-3 d-none"
                                 id="payment_div">

                                <label class="form-label">
                                    Upload Payment Slip
                                </label>

                                <input type="file"
                                       name="payment_img"
                                       class="form-control">

                                @if($message->school_fees_payment_img_url)

                                    <div class="mt-2">

                                        <a href="{{ asset($message->school_fees_payment_img_url) }}"
                                           target="_blank">

                                            View Current Payment Slip

                                        </a>

                                    </div>

                                @endif

                            </div>

                            {{-- LEAVE REQUEST --}}
                            <div id="leave_div"
                                 class="d-none">

                                {{-- REQUESTED DATE --}}
                                <div class="mb-3">

                                    <label class="form-label">
                                        Requested Date
                                    </label>

                                    <input type="text"
                                           placeholder="dd/mm/yyyy"
                                           id="requested_date"
                                           autocomplete="off"
                                           name="requested_date"
                                           class="form-control"
                                           value="{{ old('requested_date', isset($message->requested_date) ? \Carbon\Carbon::parse($message->requested_date)->format('d/m/Y') : now()->format('d/m/Y')) }}">

                                </div>

                                {{-- REQUESTED STATUS --}}
                                <div class="mb-3">

                                    <label class="form-label">
                                        Leave Type
                                    </label>

                                    <select name="requested_status"
                                            class="form-control">

                                        <option value="FullDay"
                                            {{ old('requested_status', $message->requested_status) == 'FullDay' ? 'selected' : '' }}>
                                            Full Day
                                        </option>

                                        <option value="HalfDay"
                                            {{ old('requested_status', $message->requested_status) == 'HalfDay' ? 'selected' : '' }}>
                                            Half Day
                                        </option>

                                    </select>

                                </div>

                            </div>

                            {{-- BUTTON --}}
                            <button type="submit"
                                    class="btn btn-primary">

                                Update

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

<script>

function toggleFields()
{
    let type =
        document.getElementById(
            'receiver_type'
        ).value;

    let teacherDiv =
        document.getElementById(
            'teacher_div'
        );

    let paymentDiv =
        document.getElementById(
            'payment_div'
        );

    let leaveDiv =
        document.getElementById(
            'leave_div'
        );

    teacherDiv.classList.add('d-none');

    paymentDiv.classList.add('d-none');

    leaveDiv.classList.add('d-none');

    if(type == 'SpecificTeacher')
    {
        teacherDiv.classList.remove('d-none');
    }

    else if(type == 'SchoolFeesPayment')
    {
        paymentDiv.classList.remove('d-none');
    }

    else if(type == 'LeaveRequest')
    {
        leaveDiv.classList.remove('d-none');
    }
}

document.addEventListener(
    'DOMContentLoaded',
    function ()
    {
        toggleFields();

        document
            .getElementById('receiver_type')
            .addEventListener(
                'change',
                toggleFields
            );

        flatpickr("#requested_date", {

            enableTime: false,

            dateFormat: "d/m/Y",

            defaultDate:
                '{{ isset($message->requested_date) ? \Carbon\Carbon::parse($message->requested_date)->format("d/m/Y") : now()->format("d/m/Y") }}'
        });

    }
);

function confirmSubmit()
{
    return confirm(
        "Are you sure want to update ?"
    );
}

</script>

@endsection