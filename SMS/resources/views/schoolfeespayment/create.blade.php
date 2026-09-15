@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col mt-3">
            <h4 class="my-3 fw-bold">@lang('localizationkeys.PaySchoolFees')</h4>

            <div class="form-background" style="background-color: rgba(255, 255, 255, 0.7); padding: 20px; border-radius: 10px;">

                {{-- Display validation errors --}}
                @if ($errors->any())
                    <div class="alert alert-danger">
                        <ul>
                            @foreach ($errors->all() as $error)
                                <li>{{ $error }}</li>
                            @endforeach
                        </ul>
                    </div>
                @endif
                <form action="{{ route('schoolfeespayment.store') }}" method="POST" enctype="multipart/form-data">
                    @csrf

                    {{-- Class & Student --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="class_id" class="form-label">@lang('localizationkeys.Class')</label>
                            <select class="form-control form-select" id="class_id" name="class_id" required onchange="getStudentByClassId(this)">
                                <option disabled selected>@lang('localizationkeys.SelectClass')</option>
                                @foreach($school_classes as $school_class)
                                    <option value="{{ $school_class->id }}" {{ old('class_id') == $school_class->id ? 'selected' : '' }}>
                                        {{ $school_class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="col-md-6">
                            <label for="student_id" class="form-label">@lang('localizationkeys.Students')</label>
                            <select class="form-control form-select" id="student_id" name="student_id" required>
                                <option disabled selected>@lang('localizationkeys.SelectStudent')</option>
                                {{-- JS will populate options dynamically --}}
                            </select>
                        </div>
                    </div>

                    {{-- Fees & Payment Date --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="class_fees" class="form-label">@lang('localizationkeys.SchoolFeesAmount')</label>
                            <input type="number" id="class_fees" name="class_fees" class="form-control" readonly value="{{ old('class_fees', 0) }}">
                        </div>
                        <div class="col-md-6">
                            <label for="payment_date" class="form-label">@lang('localizationkeys.PaymentDate')</label>
                            <input type="text" id="payment_date" name="payment_date" autocomplete="off" placeholder="dd/mm/yyyy" class="form-control" value="{{ old('payment_date') }}" required>
                        </div>
                    </div>

                    {{-- Ferry & Hostel Fees --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="ferry_fees" class="form-label">@lang('localizationkeys.FerryTakeAmount')</label>
                            <input type="number" id="ferry_fees" name="ferry_fees" class="form-control" readonly value="{{ old('ferry_fees', 0) }}">
                        </div>
                        <div class="col-md-6">
                            <label for="hostel_fees" class="form-label">@lang('localizationkeys.HostelStayAmount')</label>
                            <input type="number" id="hostel_fees" name="hostel_fees" class="form-control" readonly value="{{ old('hostel_fees', 0) }}">
                        </div>
                    </div>

                    {{-- Payment Method & Reference --}}
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label for="payment_method" class="form-label">@lang('localizationkeys.PaymentMethod')</label>
                            <select class="form-control form-select" id="payment_method" name="payment_method" required>
                                <option value="Cash" {{ old('payment_method') == 'Cash' ? 'selected' : '' }}>@lang('localizationkeys.Cash')</option>
                                <option value="Bank Transfer" {{ old('payment_method') == 'Bank Transfer' ? 'selected' : '' }}>Bank Transfer</option>
                                <option value="KPay" {{ old('payment_method') == 'KPay' ? 'selected' : '' }}>KPay</option>
                                <option value="CBPay" {{ old('payment_method') == 'CBPay' ? 'selected' : '' }}>CBPay</option>
                                <option value="AYApay" {{ old('payment_method') == 'AYApay' ? 'selected' : '' }}>AYAPay</option>
                            </select>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label for="reference_no" class="form-label">@lang('localizationkeys.ReferenceNo')</label>
                            <input type="text" class="form-control" id="reference_no" name="reference_no" placeholder="Enter reference number" value="{{ old('reference_no') }}">
                        </div>

                        <div class="col-md-6 mb-3">
                            <label for="fees_status" class="form-label">@lang('localizationkeys.FeesStatus')</label>
                            <select class="form-control form-select" id="fees_status" name="fees_status" required>
                                <option value="" disabled selected>@lang('localizationkeys.SelectFeesStatus')</option>
                                <option value="paid" {{ old('fees_status') == 'paid' ? 'selected' : '' }}>@lang('localizationkeys.Paid')</option>
                                <option value="unpaid" {{ old('fees_status') == 'unpaid' ? 'selected' : '' }}>@lang('localizationkeys.Unpaid')</option>
                            </select>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label for="total" class="form-label">@lang('localizationkeys.TotalAmount')</label>
                            <input type="number" id="total" name="total" class="form-control" readonly value="{{ old('total', 0) }}">
                        </div>

                        <input type="hidden" id="amount" name="amount" value="{{ old('amount', 0) }}">

                        {{-- Remarks --}}
                        <div class="col-md-6 mb-3">
                            <label for="remarks" class="form-label">@lang('localizationkeys.Remarks')</label>
                            <textarea class="form-control" id="remarks" name="remarks" rows="3" placeholder="Enter any additional remarks...">{{ old('remarks') }}</textarea>
                        </div>

                        {{-- Upload Receipt --}}
                        <div class="col-md-6 mb-3">
                            <label for="event_image_url" class="form-label">@lang('localizationkeys.UploadReceipt')</label>
                            <div class="upload-container">
                                <img id="previewEventImage" src="{{ old('event_image_url', '/public/preview.svg') }}" alt="Preview" style="width:100px; height:100px">
                                <input class="form-control" type="file" id="event_image_url" name="event_image_url" accept="image/*">
                            </div>
                        </div>
                    </div>

                    {{-- Buttons --}}
                    <div class="submit-container">
                        <button type="submit" class="btn btn-outline-primary">@lang('localizationkeys.Save')</button>
                        <a href="{{ route('schoolfeespayment.index') }}" class="btn btn-outline-danger">@lang('localizationkeys.Cancel')</a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>
<script>
document.addEventListener("DOMContentLoaded", function() {
    const oldClassId = "{{ old('class_id') }}";
    const oldStudentId = "{{ old('student_id') }}";

    // If a class was previously selected, load students automatically
    if(oldClassId) {
        const classSelect = document.getElementById('class_id');
        classSelect.value = oldClassId;
        getStudentByClassId(classSelect, oldStudentId);
    }
});

// Load students dynamically
function getStudentByClassId(selectElement, preselectStudentId = null) {
    const classId = selectElement.value;
    const studentSelect = document.getElementById('student_id');

    studentSelect.innerHTML = `<option disabled selected>Loading...</option>`;
    studentSelect.disabled = true;

    fetch(`/getstudentsbyclassId/${classId}`)
        .then(res => res.json())
        .then(data => {
            if(data.success) {
                studentSelect.innerHTML = `<option disabled selected>@lang('localizationkeys.SelectStudent')</option>`;
                data.students.forEach(student => {
                    const selected = (preselectStudentId == student.id) ? 'selected' : '';
                    studentSelect.innerHTML += `<option value="${student.id}" ${selected}>${student.first_name}</option>`;
                });
                studentSelect.disabled = false;

                studentSelect.onchange = function() {
                    loadStudentFees(this.value);
                };

                // Load fees for preselected student
                if(preselectStudentId) loadStudentFees(preselectStudentId);
            } else {
                alert(data.error || "Failed to load students.");
            }
        })
        .catch(err => console.error('Error loading students:', err));
}

// Load fees dynamically
function loadStudentFees(studentId) {
    fetch(`/getStudentFees/${studentId}`)
        .then(res => res.json())
        .then(fees => {
            if(!fees || fees.error) return;
            document.getElementById('class_fees').value  = parseFloat(fees.class_fees).toFixed(2);
            document.getElementById('ferry_fees').value  = parseFloat(fees.ferry_fees).toFixed(2);
            document.getElementById('hostel_fees').value = parseFloat(fees.hostel_fees).toFixed(2);
            document.getElementById('total').value       = parseFloat(fees.total).toFixed(2);
            document.getElementById('amount').value      = parseFloat(fees.total).toFixed(2);
        })
        .catch(err => console.error('Error loading fees:', err));
}

// Preview uploaded receipt
document.getElementById('event_image_url').addEventListener('change', function(event) {
    const file = event.target.files[0];
    const previewImage = document.getElementById('previewEventImage');
    if(file) {
        const reader = new FileReader();
        reader.onload = function(e) {
            previewImage.src = e.target.result;
        };
        reader.readAsDataURL(file);
    } else {
        previewImage.src = '/public/preview.svg';
    }
});

// Flatpickr for payment date
flatpickr("#payment_date", {
    enableTime: false,
    dateFormat: "d/m/Y",
    defaultDate: "{{ old('payment_date') }}"
});
</script>
@endsection
