@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <h2 class="mb-4 fw-bold">@lang('localizationkeys.EditSchoolFeesPayment')</h2>
                <div class="form-background"
                    style="background-color: rgba(255, 255, 255, 0.7); padding: 20px; border-radius: 10px;">
                    <form action="{{ route('schoolfeespayment.update', $payment->id) }}" method="POST"
                        enctype="multipart/form-data">
                        @csrf
                        @method('PUT')

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="class_id" class="form-label">@lang('localizationkeys.Class')</label>
                                <select class="form-control form-select" id="class_id" name="class_id" required @readonly(true)
                                    onchange="getStudentByClassId(this)">
                                    <option disabled>@lang('localizationkeys.SelectClass')</option>
                                    @foreach($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}" {{ $payment->class_id == $school_class->id ? 'selected' : '' }}>
                                            {{ $school_class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>                                  
                            <div class="col-md-6">
                                <label for="student_id" class="form-label">@lang('localizationkeys.Students')</label>
                                <select class="form-control form-select" id="student_id" name="student_id" required @readonly(true)>
                                    <option disabled>@lang('localizationkeys.SelectStudent')</option>
                                    @foreach($students as $student)
                                        <option value="{{ $student->student->id }}" {{ $payment->student_id == $student->student->id ? 'selected' : '' }}>
                                            {{ $student->student->id_card_number ?? '' }}
                                            {{ $student->student->last_name ?? '' }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="ferry_take_amount" class="form-label">@lang('localizationkeys.FerryTakeAmount')</label>
                                <input readonly type="number" step="0.01" class="form-control" id="ferry_take_amount" name="ferry_fees" 
                                    value="{{ $payment->class->ferry_take_fees ?? 0 }}" required placeholder="Enter ferry take amount">
                            </div>
                            <div class="col-md-6">
                                <label for="hostel_stay_amount" class="form-label">@lang('localizationkeys.HostelStayAmount')</label>
                                <input readonly type="number" step="0.01" class="form-control" id="hostel_stay_amount" name="hostel_fees"
                                    value="{{ $payment->class->hostel_stay_fees ?? 0 }}" required placeholder="Enter hostel stay amount">
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="amount" class="form-label">@lang('localizationkeys.TotalAmount')</label>
                                <input readonly type="number" step="0.01" class="form-control" id="amount" name="amount"
                                    value="{{ $payment->amount }}" required placeholder="Enter school fees amount">
                            </div>
                            <div class="col-md-6">
                                <label for="payment_date"
                                    class="form-label">@lang('localizationkeys.PaymentMonthDate')</label>
                                <input type="text" class="form-control" id="payment_date" name="payment_date" autocomplete="off"
                                    value="{{ \Carbon\Carbon::parse($payment->payment_date)->format('d/m/Y') }}" required>
                            </div>
                        </div>

                        <div class="row mb-3">

                            <div class="col-md-6">
                                <label for="payment_method"
                                    class="form-label">@lang('localizationkeys.PaymentMethod')</label>
                                <select class="form-control form-select" id="payment_method" name="payment_method" required>
                                    @foreach($paymentMethods as $method)
                                        <option value="{{ $method }}" {{ $payment->payment_method == $method ? 'selected' : '' }}>
                                            {{ $method }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label for="reference_no" class="form-label">@lang('localizationkeys.ReferenceNo')</label>
                                <input type="text" class="form-control" id="reference_no" name="reference_no"
                                    value="{{ $payment->reference_no }}" placeholder="Enter reference number">
                            </div>
                        </div>

                        <div class="row mb-3">

                            <div class="col-md-6">
                                <label for="fees_status" class="form-label">@lang('localizationkeys.FeesStatus')</label>
                                <select class="form-control form-select" id="fees_status" name="fees_status" required>
                                    @foreach($feesStatuses as $status)
                                        <option value="{{ $status }}" {{ $payment->fees_status == $status ? 'selected' : '' }}>
                                            {{ ucfirst($status) }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                            <div class="col-md-6 mb-3">
                                <label for="remarks" class="form-label">@lang('localizationkeys.Remarks')</label>
                                <textarea class="form-control" id="remarks" name="remarks" rows="3"
                                    placeholder="Enter any additional remarks...">{{ $payment->remarks }}</textarea>
                            </div>
                        </div>
                        <div class="mb-3">
                            <label for="event_image_url" class="form-label">@lang('localizationkeys.UploadReceipt')</label>
                            <div class="upload-container">
                                <img id="previewEventImage" src="{{ $payment->event_image_url ?? '/public/preview.svg' }}"
                                    alt="Preview" style="width:100px; height:100px">
                                <input class="form-control" type="file" id="event_image_url" name="event_image_url"
                                    accept="image/*">
                            </div>
                        </div>

                        <div class="submit-container">
                            <button type="submit" class="btn btn-outline-primary">
                                @lang('localizationkeys.Update')</button>
                            <a href="{{ route('schoolfeespayment.index') }}">
                             <button type="button"  class=" px-3 btn btn-outline-danger">
                            @lang('localizationkeys.Cancel')
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>

    <script>
        function getStudentByClassId(selectElement) {
            const classId = selectElement.value;
            const studentSelect = document.getElementById('student_id');
            studentSelect.innerHTML = `<option disabled selected>Loading...</option>`;
            studentSelect.disabled = true;

            fetch(`/getstudentsbyclassId/${classId}`)
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        studentSelect.innerHTML = `<option disabled selected>Select student</option>`;
                        data.students.forEach(student => {
                            studentSelect.innerHTML += `<option value="${student.id}">${student.first_name}</option>`;
                        });
                        studentSelect.disabled = false;
                    } else {
                        alert(data.error || "Failed to load students.");
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    alert('Failed to load students.');
                });
        }

        document.getElementById('event_image_url').addEventListener('change', function (event) {
            const file = event.target.files[0];
            const previewImage = document.getElementById('previewEventImage');
            if (file) {
                const reader = new FileReader();
                reader.onload = function (e) {
                    previewImage.src = e.target.result;
                    previewImage.style.display = 'block';
                };
                reader.readAsDataURL(file);
            } else {
                previewImage.src = '{{ $payment->event_image_url ?? "/public/preview.svg" }}';
            }
        });
         flatpickr("#payment_date", {
            enableTime: false,
            dateFormat: "d/m/Y",
            defaultDate: "{{ old('payment_date') }}"
        });
    </script>
@endsection