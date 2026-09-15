@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10">

            <div class="d-flex justify-content-between align-items-center my-3 px-3">
                <p class="fw-bold mb-0" style="font-size: 20px">
                    Add Leave Request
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

                        <form action="{{ route('leaverequests.store') }}"
                              method="POST"
                              enctype="multipart/form-data">

                            @csrf

                            {{-- STUDENT --}}
                            <input type="hidden" name="student_id" value="{{ auth()->id() }}">

                            {{-- CLASS --}}
                            <input type="hidden" name="class_id" value="{{ $promotion->class_id ?? '' }}">

                            {{-- TEACHER --}}
                            <input type="hidden" name="teacher_id" value="{{ $classOwnerTeacher->id ?? '' }}">

                            <div class="alert alert-info">
                                Sending to Teacher:
                                <b>{{ $classOwnerTeacher->first_name ?? '' }} {{ $classOwnerTeacher->last_name ?? '' }}</b>
                            </div>

                            <div class="mb-3">
                                <label>Leave Type</label>
                                <select name="leave_type" class="form-control">
                                    <option>Sick</option>
                                    <option>Casual</option>
                                    <option>Emergency</option>
                                </select>
                            </div>

                            <div class="mb-3">
                                <label>Day Type</label>
                                <select name="leave_day_behavior" class="form-control">
                                    <option value="FullDayLeave">Full Day</option>
                                    <option value="HalfDayLeave">Half Day</option>
                                </select>
                            </div>

                            <div class="mb-3">
                                <label>From</label>
                                <input type="date" name="from_date" class="form-control">
                            </div>

                            <div class="mb-3">
                                <label>To</label>
                                <input type="date" name="to_date" class="form-control">
                            </div>

                            <div class="mb-3">
                                <label>Reason</label>
                                <textarea name="reason" class="form-control"></textarea>
                            </div>

                            <button class="btn btn-primary">Send</button>
                            <a href="{{ route('leaverequests.index') }}" class="btn btn-secondary">Back</a>

                        </form>

                    </div>
                </div>
            </div>

        </div>
    </div>
</div>

@endsection