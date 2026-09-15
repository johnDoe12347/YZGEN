@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10 col-xl-10 col-xxl-10">

            <div class="p-3">

                <h4>MessageBOX List</h4>

                {{-- SUCCESS --}}
                @if(session('success'))
                    <div class="alert alert-success alert-dismissible fade show">
                        {{ session('success') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                    </div>
                @endif

                {{-- ERROR --}}
                @if(session('error'))
                    <div class="alert alert-danger alert-dismissible fade show">
                        {{ session('error') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                    </div>
                @endif

                {{-- ADD BUTTON --}}
                @if(auth()->user()->role === 'Student')
                    <a href="{{ route('messagebox.create') }}"
                       class="btn btn-primary mb-3">
                        Create New Message
                    </a>
                @endif

                {{-- FILTER --}}
                <form method="GET"
                      action="{{ route('messagebox.index') }}"
                      class="mb-3">

                    <div class="row">

                        {{-- DATE FILTER --}}
                        <div class="col-md-3">
                            <label><strong>Sent Date</strong></label>

                            <input type="text"
                                   id="sent_date"
                                   name="sent_date"
                                   class="form-control"
                                   placeholder="dd/mm/yyyy"
                                   autocomplete="off"
                                   value="{{ request('sent_date') }}">
                        </div>

                    @if(auth()->user()->role === 'Admin' || auth()->user()->role === 'Teacher')
                        {{-- STUDENT NAME SEARCH --}}
                          <div class="col-md-3">
                            <label><strong>Student Name</strong></label>
                            <input type="text"
                                   name="student_name"
                                   class="form-control"
                                   placeholder="Search student..."
                                   value="{{ request('student_name') }}">
                        </div>
                        @endif

                        {{-- TYPE --}}
                        <div class="col-md-3">
                            <label><strong>Type</strong></label>

                            <select name="receiver_type"
                                    class="form-control">

                                <option value="">All</option>

                                <option value="General" {{ request('receiver_type') == 'General' ? 'selected' : '' }}>
                                    General
                                </option>

                                <option value="SpecificTeacher" {{ request('receiver_type') == 'SpecificTeacher' ? 'selected' : '' }}>
                                    Specific Teacher
                                </option>

                                <option value="SchoolFeesPayment" {{ request('receiver_type') == 'SchoolFeesPayment' ? 'selected' : '' }}>
                                    School Fees Payment
                                </option>

                                <option value="LeaveRequest" {{ request('receiver_type') == 'LeaveRequest' ? 'selected' : '' }}>
                                    Leave Request
                                </option>

                            </select>
                        </div>

                        {{-- SEARCH BUTTON --}}
                        <div class="col-md-3 d-flex align-items-end">
                            <button class="btn btn-primary">
                                Search
                            </button>
                        </div>

                    </div>

                </form>

                {{-- TABLE --}}
                <table class="table table-bordered">

                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Sender</th>
                            <th>Grade</th>
                            <th>Type</th>
                            <th>Receiver</th>
                            <th>Subject</th>
                            <th>Message</th>
                            <th>Leave Date</th>
                            <th>Leave Type</th>
                            <th>Comments</th>
                            <th>Sent At</th>
                            <th>Reply At</th>
                            <th>Status</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody>

                        @forelse($messages as $key => $s)

                            <tr>

                                <td>{{ $messages->firstItem() + $key }}</td>

                                {{-- SENDER --}}
                                <td>
                                    {{ $s->sender->first_name ?? '-' }}
                                    {{ $s->sender->last_name ?? '' }}
                                </td>

                                {{-- GRADE --}}
                                <td>
                                    {{ $s->schoolClass->class_name ?? '-' }}
                                </td>

                                {{-- TYPE --}}
                                <td>
                                    @if($s->receiver_type == 'General')
                                        <span class="badge bg-info">General</span>

                                    @elseif($s->receiver_type == 'SpecificTeacher')
                                        <span class="badge bg-primary">Teacher</span>

                                    @elseif($s->receiver_type == 'SchoolFeesPayment')
                                        <span class="badge bg-warning">Fees Payment</span>

                                    @elseif($s->receiver_type == 'LeaveRequest')
                                        <span class="badge bg-success">Leave Request</span>
                                    @endif
                                </td>

                                {{-- RECEIVER --}}
                                <td>
                                    @if($s->receiver_type == 'General')
                                        General

                                    @elseif($s->receiver_type == 'LeaveRequest')
                                        {{ $s->receiver->first_name ?? '-' }}
                                        {{ $s->receiver->last_name ?? '' }}

                                    @elseif($s->receiver_type == 'SchoolFeesPayment')
                                        School

                                    @else
                                        {{ $s->receiver->first_name ?? '-' }}
                                        {{ $s->receiver->last_name ?? '' }}
                                    @endif
                                </td>

                                {{-- SUBJECT --}}
                                <td>{{ $s->subject ?? '-' }}</td>

                                {{-- MESSAGE --}}
                                <td>{{ $s->message }}</td>

                                {{-- LEAVE DATE --}}
                                <td>
                                    @if($s->receiver_type == 'LeaveRequest' && $s->requested_date)
                                        {{ \Carbon\Carbon::parse($s->requested_date)->format('d M Y') }}
                                    @else
                                        -
                                    @endif
                                </td>

                                {{-- LEAVE TYPE --}}
                                <td>
                                    @if($s->receiver_type == 'LeaveRequest')
                                        {{ $s->requested_status ?? '-' }}
                                    @else
                                        -
                                    @endif
                                </td>

                                {{-- COMMENTS --}}
                                <td>{{ $s->comments ?? '-' }}</td>

                                {{-- SENT --}}
                                <td>
                                    {{ \Carbon\Carbon::parse($s->created_at)->format('d M Y h:i A') }}
                                </td>

                                {{-- REPLY --}}
                                <td>
                                    @if($s->updated_at)
                                        {{ \Carbon\Carbon::parse($s->updated_at)->format('d M Y h:i A') }}
                                    @else
                                        -
                                    @endif
                                </td>

                                {{-- STATUS --}}
                                <td>
                                    @if($s->status == 'Open')
                                        <span class="badge bg-warning">Open</span>
                                    @elseif($s->status == 'Seen')
                                        <span class="badge bg-success">Seen</span>
                                    @elseif($s->status == 'Closed')
                                        <span class="badge bg-dark">Closed</span>
                                    @endif
                                </td>

                                {{-- ACTION --}}
                                <td>

                                    {{-- VIEW --}}
                                    @if(auth()->user()->role === 'Admin' || auth()->user()->role === 'Teacher')
                                        <a href="{{ route('messagebox.show', $s->id) }}"
                                           class="btn btn-info btn-sm">
                                            View
                                        </a>
                                    @endif

                                    {{-- STUDENT --}}
                                    @if(auth()->user()->role === 'Student')

                                        @php
                                            $canEditDelete =
                                                empty($s->comments)
                                                || $s->comments == '-';
                                        @endphp

                                        @if($canEditDelete)

                                            <a href="{{ route('messagebox.edit', $s->id) }}"
                                               class="btn btn-primary btn-sm">
                                                Edit
                                            </a>

                                            <form action="{{ route('messagebox.destroy', $s->id) }}"
                                                  method="POST"
                                                  style="display:inline">

                                                @csrf
                                                @method('DELETE')

                                                <button class="btn btn-danger btn-sm"
                                                        onclick="return confirm('Are you sure?')">
                                                    Delete
                                                </button>

                                            </form>

                                        @else

                                            <button class="btn btn-secondary btn-sm" disabled>Edit</button>
                                            <button class="btn btn-secondary btn-sm" disabled>Delete</button>

                                        @endif

                                    @endif

                                </td>

                            </tr>

                        @empty
                            <tr>
                                <td colspan="14" class="text-center">
                                    No messages found
                                </td>
                            </tr>
                        @endforelse

                    </tbody>

                </table>

                {{ $messages->links() }}

            </div>

        </div>

    </div>
</div>

{{-- DATE PICKER --}}
<script>
$(document).ready(function () {
    flatpickr("#sent_date", {
        dateFormat: "d/m/Y",
        allowInput: true
    });
});
</script>

@endsection