@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10 col-xl-10 col-xxl-10">

            <div class="p-3">

                <h4>Leave Request Detail</h4>

                {{-- SUCCESS MESSAGE --}}
                <div id="successMsg" class="alert alert-success d-none">
                    Leave request updated successfully
                </div>

                {{-- ERROR MESSAGE --}}
                @if(session('error'))
                    <div class="alert alert-danger alert-dismissible fade show">
                        {{ session('error') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                    </div>
                @endif

                <div class="card shadow-sm">

                    <div class="card-body">

                        {{-- STUDENT --}}
                        <p>
                            <strong>Student :</strong>
                            {{ $leaveRequest->student->first_name ?? '-' }}
                            {{ $leaveRequest->student->last_name ?? '' }}
                        </p>

                        {{-- GRADE --}}
                        <p>
                            <strong>Grade :</strong>
                            {{ $leaveRequest->class->class_name ?? '-' }}
                        </p>

                        {{-- TOTAL LEAVE DAYS (FROM MODEL ACCESSOR) --}}
                        <p>
                            <strong>Total Leave Days :</strong>
                            {{ $leaveRequest->total_leave_days }}
                        </p>

                        {{-- TEACHER --}}
                        <p>
                            <strong>Teacher :</strong>
                            {{ $leaveRequest->teacher->first_name ?? '-' }}
                            {{ $leaveRequest->teacher->last_name ?? '' }}
                        </p>

                        {{-- LEAVE TYPE --}}
                        <p>
                            <strong>Leave Type :</strong>
                            {{ $leaveRequest->leave_type ?? '-' }}
                        </p>

                        {{-- LEAVE BEHAVIOR --}}
                        <p>
                            <strong>Leave Behavior :</strong>
                            {{ $leaveRequest->leave_day_behavior ?? '-' }}
                        </p>

                        {{-- FROM DATE --}}
                        <p>
                            <strong>From Date :</strong>
                            {{ $leaveRequest->from_date }}
                        </p>

                        {{-- TO DATE --}}
                        <p>
                            <strong>To Date :</strong>
                            {{ $leaveRequest->to_date }}
                        </p>

                        {{-- REASON --}}
                        <p>
                            <strong>Reason :</strong><br>
                            {{ $leaveRequest->reason ?? '-' }}
                        </p>

                        <hr>

                        {{-- STATUS --}}
                        <div class="mb-3">
                            <label><strong>Status</strong></label>

                            <select id="statusBox" class="form-control">
                                <option value="Pending" {{ $leaveRequest->status == 'Pending' ? 'selected' : '' }}>
                                    Pending
                                </option>

                                <option value="Approved" {{ $leaveRequest->status == 'Approved' ? 'selected' : '' }}>
                                    Approved
                                </option>

                                <option value="Rejected" {{ $leaveRequest->status == 'Rejected' ? 'selected' : '' }}>
                                    Rejected
                                </option>
                            </select>
                        </div>

                        {{-- REMARK --}}
                        <div class="mb-3">
                            <label><strong>Teacher Remark</strong></label>

                            <textarea id="remarkBox"
                                      class="form-control"
                                      rows="4"
                                      placeholder="Write teacher remark here...">{{ old('teacher_remark', $leaveRequest->teacher_remark) }}</textarea>
                        </div>

                        {{-- BUTTON --}}
                        <button type="button" id="backBtn" class="btn btn-secondary">
                            Back And Save
                        </button>

                    </div>

                </div>

            </div>

            @include('layouts.footer')

        </div>

    </div>
</div>

{{-- =========================
    AJAX SCRIPT (FIXED)
========================= --}}
<script>
document.getElementById('backBtn').addEventListener('click', function () {

    if (!confirm("Are you sure you want to save and go back?")) {
        return;
    }

    let status = document.getElementById('statusBox').value;
    let remark = document.getElementById('remarkBox').value.trim();
    let leaveId = "{{ $leaveRequest->id }}";

    fetch("/leaverequests/" + leaveId, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Accept": "application/json",
            "X-CSRF-TOKEN": "{{ csrf_token() }}",
            "X-HTTP-Method-Override": "PUT"
        },
        body: JSON.stringify({
            status: status,
            teacher_remark: remark
        })
    })
    .then(async response => {

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(errorText);
        }

        return response.json();
    })
    .then(data => {

        document.getElementById('successMsg').classList.remove('d-none');
        document.getElementById('backBtn').disabled = true;

        setTimeout(() => {
            window.location.href = "{{ route('leaverequests.index') }}";
        }, 1000);

    })
    .catch(error => {
        console.error(error);
        alert("Failed to save. Check Laravel logs.");
    });

});
</script>

@endsection