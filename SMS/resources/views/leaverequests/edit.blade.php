@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10">

            <div class="d-flex justify-content-between align-items-center my-3 px-3">
                <p class="fw-bold mb-0" style="font-size: 20px">
                    Edit Leave Request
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

                    {{-- ❌ BLOCK EDIT IF NOT PENDING --}}
                    @if($leaveRequest->status != 'Pending')
                        <div class="alert alert-warning">
                            This leave request is already <b>{{ $leaveRequest->status }}</b> and cannot be edited.
                        </div>
                    @endif

                    <div class="p-3 border bg-white shadow-sm">

                        <form action="{{ route('leaverequests.update', $leaveRequest->id) }}"
                              method="POST">

                            @csrf
                            @method('PUT')

                            {{-- LEAVE TYPE --}}
                            <div class="mb-3">
                                <label>Leave Type</label>
                                <select name="leave_type" class="form-control"
                                    {{ $leaveRequest->status != 'Pending' ? 'disabled' : '' }}>

                                    <option value="Sick"
                                        {{ $leaveRequest->leave_type == 'Sick' ? 'selected' : '' }}>
                                        Sick
                                    </option>

                                    <option value="Casual"
                                        {{ $leaveRequest->leave_type == 'Casual' ? 'selected' : '' }}>
                                        Casual
                                    </option>

                                    <option value="Emergency"
                                        {{ $leaveRequest->leave_type == 'Emergency' ? 'selected' : '' }}>
                                        Emergency
                                    </option>

                                </select>
                            </div>

                            {{-- DAY TYPE --}}
                            <div class="mb-3">
                                <label>Day Type</label>
                                <select name="leave_day_behavior" class="form-control"
                                    {{ $leaveRequest->status != 'Pending' ? 'disabled' : '' }}>

                                    <option value="FullDayLeave"
                                        {{ $leaveRequest->leave_day_behavior == 'FullDayLeave' ? 'selected' : '' }}>
                                        Full Day
                                    </option>

                                    <option value="HalfDayLeave"
                                        {{ $leaveRequest->leave_day_behavior == 'HalfDayLeave' ? 'selected' : '' }}>
                                        Half Day
                                    </option>

                                </select>
                            </div>

                            {{-- FROM DATE --}}
                            <div class="mb-3">
                                <label>From Date</label>
                                <input type="date"
                                       name="from_date"
                                       class="form-control"
                                       value="{{ $leaveRequest->from_date ? \Carbon\Carbon::parse($leaveRequest->from_date)->format('Y-m-d') : '' }}"
                                       {{ $leaveRequest->status != 'Pending' ? 'disabled' : '' }}>
                            </div>

                            {{-- TO DATE --}}
                            <div class="mb-3">
                                <label>To Date</label>
                                <input type="date"
                                       name="to_date"
                                       class="form-control"
                                       value="{{ $leaveRequest->to_date ? \Carbon\Carbon::parse($leaveRequest->to_date)->format('Y-m-d') : '' }}"
                                       {{ $leaveRequest->status != 'Pending' ? 'disabled' : '' }}>
                            </div>

                            {{-- REASON --}}
                            <div class="mb-3">
                                <label>Reason</label>
                                <textarea name="reason"
                                          class="form-control"
                                          {{ $leaveRequest->status != 'Pending' ? 'disabled' : '' }}>{{ $leaveRequest->reason }}</textarea>
                            </div>

                            {{-- BUTTONS --}}
                            <div class="d-flex gap-2">

                                <button type="submit"
                                        class="btn btn-primary"
                                        {{ $leaveRequest->status != 'Pending' ? 'disabled' : '' }}>
                                    Update
                                </button>

                                <a href="{{ route('leaverequests.index') }}"
                                   class="btn btn-secondary">
                                    Back
                                </a>

                            </div>

                        </form>

                    </div>

                </div>
            </div>

        </div>
    </div>
</div>

@endsection