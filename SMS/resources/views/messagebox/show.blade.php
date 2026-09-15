@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10 col-xl-10 col-xxl-10">

            <div class="p-3">

                <h4>MessageBOX Details</h4>

                {{-- SUCCESS ALERT --}}
                <div id="successMsg"
                     class="alert alert-success d-none">

                    Comment saved successfully

                </div>

                <div class="card">

                    <div class="card-body">

                        {{-- SENDER --}}
                        <p>
                            <strong>Sender:</strong>
                            {{ $message->sender->first_name ?? '-' }}
                            {{ $message->sender->last_name ?? '' }}
                        </p>

                        {{-- GRADE --}}
                        <p>
                            <strong>Grade:</strong>
                            {{ $message->schoolClass->class_name ?? '-' }}
                        </p>

                        {{-- TYPE --}}
                        <p>
                            <strong>Type:</strong>

                            @if($message->receiver_type == 'General')
                                <span class="badge bg-info">General</span>

                            @elseif($message->receiver_type == 'SpecificTeacher')
                                <span class="badge bg-primary">Specific Teacher</span>

                            @elseif($message->receiver_type == 'SchoolFeesPayment')
                                <span class="badge bg-warning">School Fees Payment</span>

                            @elseif($message->receiver_type == 'LeaveRequest')
                                <span class="badge bg-success">Leave Request</span>
                            @endif

                        </p>

                        {{-- RECEIVER --}}
                        <p>
                            <strong>Receiver:</strong>

                            @if($message->receiver_type == 'General')

                                General

                            @elseif($message->receiver_type == 'SchoolFeesPayment')

                                School

                            @elseif($message->receiver_type == 'LeaveRequest')

                                {{-- CLASS OWNER TEACHER --}}
                                {{ $message->receiver->first_name ?? '-' }}
                                {{ $message->receiver->last_name ?? '' }}

                                <span class="badge bg-success ms-1">
                                    Class Owner
                                </span>

                            @else

                                {{ $message->receiver->first_name ?? '-' }}
                                {{ $message->receiver->last_name ?? '' }}

                            @endif
                        </p>

                        {{-- SUBJECT --}}
                        <p>
                            <strong>Subject:</strong>
                            {{ $message->subject ?? '-' }}
                        </p>

                        {{-- MESSAGE --}}
                        <p>
                            <strong>Message:</strong>
                            <br>
                            {{ $message->message }}
                        </p>

                        {{-- LEAVE REQUEST --}}
                        @if($message->receiver_type == 'LeaveRequest')

                            <hr>

                            <p>
                                <strong>Requested Date:</strong>
                                @if($message->requested_date)
                                    {{ \Carbon\Carbon::parse($message->requested_date)->format('d M Y') }}
                                @else
                                    -
                                @endif
                            </p>

                            <p>
                                <strong>Leave Type:</strong>
                                {{ $message->requested_status ?? '-' }}
                            </p>

                        @endif

                        {{-- PAYMENT IMAGE --}}
                        @if($message->school_fees_payment_img_url)

                            <hr>

                            <p>
                                <strong>Payment Slip:</strong>

                                <a href="{{ asset($message->school_fees_payment_img_url) }}"
                                   target="_blank"
                                   class="text-primary">
                                    View Payment Image
                                </a>
                            </p>

                        @endif

                        {{-- STATUS --}}
                        <p>
                            <strong>Status:</strong>

                            @if($message->status == 'Open')
                                <span class="badge bg-warning">Open</span>

                            @elseif($message->status == 'Seen')
                                <span class="badge bg-success">Seen</span>

                            @elseif($message->status == 'Closed')
                                <span class="badge bg-dark">Closed</span>
                            @endif
                        </p>

                        {{-- SENT AT --}}
                        <p>
                            <strong>Sent At:</strong>
                            {{ \Carbon\Carbon::parse($message->created_at)->format('d M Y h:i A') }}
                        </p>

                        {{-- REPLY AT --}}
                        <p>
                            <strong>Reply At:</strong>

                            @if($message->updated_at)
                                {{ \Carbon\Carbon::parse($message->updated_at)->format('d M Y h:i A') }}
                            @else
                                -
                            @endif
                        </p>

                        <hr>

                        {{-- COMMENT BOX --}}
                        <div class="mb-3">

                            <label><strong>Comment</strong></label>

                            <textarea id="commentBox"
                                      class="form-control"
                                      rows="4"
                                      placeholder="Write your comment...">{{ old('comments', $message->comments) }}</textarea>

                        </div>

                        {{-- BUTTON --}}
                        <button type="button"
                                id="backBtn"
                                class="btn btn-secondary">

                            Back And Save Comment

                        </button>

                    </div>

                </div>

            </div>

            @include('layouts.footer')

        </div>

    </div>

</div>

{{-- SCRIPT --}}
<script>

document.getElementById('backBtn').addEventListener('click', function () {

    let comment = document.getElementById('commentBox').value.trim();
    let messageId = "{{ $message->id }}";
    let confirmSave = confirm("Do you want to save this comment before going back?");

    if (!confirmSave) {
        window.location.href = "{{ route('messagebox.index') }}";
        return;
    }

    if (comment === "") {
        window.location.href = "{{ route('messagebox.index') }}";
        return;
    }

    fetch("/messagebox/" + messageId + "/comment", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": "{{ csrf_token() }}"
        },
        body: JSON.stringify({
            comments: comment
        })
    })

    .then(response => response.json())

    .then(data => {

        let msg = document.getElementById('successMsg');

        msg.classList.remove('d-none');
        msg.innerText = "Comment saved successfully ✔";

        document.getElementById('backBtn').disabled = true;

        setTimeout(() => {
            window.location.href = "{{ route('messagebox.index') }}";
        }, 1200);

    })

    .catch(error => {
        alert("Failed to save comment..!");
    });

});

</script>

@endsection