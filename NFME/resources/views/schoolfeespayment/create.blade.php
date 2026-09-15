@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <h4 class="my-3 fw-bold">@lang('localizationkeys.PaySchoolFees')</h4>

                <!-- Form wrapper with optional translucent background -->
                <div class="form-background"
                    style="background-color: rgba(255, 255, 255, 0.7); padding: 20px; border-radius: 10px;">
                    <form action="{{ route('schoolfeespayment.store') }}" method="POST" enctype="multipart/form-data">
                        @csrf

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="class_id" class="form-label"> @lang('localizationkeys.Class')</label>
                                <select class="form-control form-select" id="class_id" name="class_id" required
                                    onchange="getStudentByClassId(this)">
                                    <option selected disabled>@lang('localizationkeys.SelectClass')</option>
                                    @foreach($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}">{{ $school_class->class_name }}</option>
                                    @endforeach
                                </select>
                            </div>

                            <div class="col-md-6">
                                <label for="student_id" class="form-label"> @lang('localizationkeys.Students')</label>
                                <select class="form-control form-select" id="student_id" name="student_id" required>
                                    <option selected disabled>@lang('localizationkeys.SelectStudent')</option>
                                </select>
                            </div>
                        </div>

                        <input type="hidden" name="section_id" value="1">

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="amount" class="form-label">@lang('localizationkeys.Amount') (MMK)</label>
                                <input type="number" step="0.01" class="form-control" id="amount" name="amount" required
                                    placeholder="Enter school fees amount">
                            </div>

                            <div class="col-md-6">
                                <label for="payment_date" class="form-label">@lang('localizationkeys.PaymentDate')</label>
                                <input type="date" class="form-control" id="payment_date" name="payment_date" required>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label for="payment_method"
                                    class="form-label">@lang('localizationkeys.PaymentMethod')</label>
                                <select class="form-control form-select" id="payment_method" name="payment_method" required>
                                    <option value="Cash">@lang('localizationkeys.Cash')</option>
                                    <option value="Bank Transfer">Bank Transfer</option>
                                    <option value="KPay">@lang('localizationkeys.KPay')</option>
                                    <option value="CBPay">@lang('localizationkeys.CBPay')</option>
                                    <option value="AYApay">@lang('localizationkeys.AYAPay')</option>
                                </select>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label for="reference_no" class="form-label">@lang('localizationkeys.ReferenceNo')</label>
                                <input type="text" class="form-control" id="reference_no" name="reference_no"
                                    placeholder="Enter reference number">
                            </div>

                            <div class="col-md-6 mb-3">
                                <label for="fees_status" class="form-label"> Fees Status</label>
                                <select class="form-control form-select" id="fees_status" name="fees_status" required>
                                    <option value="1stpayment">@lang('localizationkeys.SelectFeesStatus')</option>
                                    <option value="1stpayment">@lang('localizationkeys.Paid')</option>
                                    <option value="unpaid">@lang('localizationkeys.Unpaid')</option>
                                </select>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label for="remarks" class="form-label"> @lang('localizationkeys.Remarks')</label>
                                <textarea class="form-control" id="remarks" name="remarks" rows="3"
                                    placeholder="Enter any additional remarks..."></textarea>
                            </div>

                            <div class="col-md-6">
                                <label for="event_image_url" class="form-label">
                                    @lang('localizationkeys.UploadReceipt')</label>
                                <div class="upload-container">
                                    <img id="previewEventImage" src="/public/preview.svg" alt="Preview">
                                    <input class="form-control" type="file" id="event_image_url" name="event_image_url"
                                        accept="image/*">
                                </div>
                            </div>
                        </div>

                        <div class="submit-container">
                            <button type="submit" class="btn btn-primary "><i
                                    class="fa-solid fa-check pe-2"></i>@lang('localizationkeys.Save')</button>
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
                previewImage.src = '/public/preview.svg';
            }
        });
    </script>
@endsection