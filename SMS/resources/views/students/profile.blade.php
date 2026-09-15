@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
        if ($isEnableServer) {
            $studentProfileImgPath = $imagePathPrefix . '/studentDashboardImg/studentProfile.png';
        } else {
            $studentProfileImgPath = '/studentDashboardImg/studentProfile.png';
        }   
@endphp
@section('content')
    <style>
        .no-bold-th th {
            font-weight: normal !important;
        }
        .no-bold-td td {
            font-weight: bold !important;
        }
    </style>
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <!-- MAIN CONTENT -->
            <div class="col-12 col-lg-10">
                <div class="pt-2 px-2 px-md-4">
                    @php
                        $role = Auth::user()->role;
                        $userRole = \App\Models\Role::where('name', $role)->first();
                    @endphp
                    <!-- HEADER -->
                    <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-center mb-3">
                        <p class="fw-bold mb-2 mb-md-0" style="font-size:1.6rem;">
                            @lang('localizationkeys.StudentProfile')
                        </p>
                        @include('session-messages')
                        <div>
                            @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                            <a href="{{ url()->previous() }}" class="btn btn-outline-primary btn-sm mb-1 mb-md-0">
                                @lang('localizationkeys.Back')
                            </a>
                                <a href="{{ route('student.password.edit', $student->id) }}" class="btn btn-outline-primary btn-sm ms-md-2">
                                    @lang('localizationkeys.ResetPassword')
                                </a>
                                @if(!$student->is_inactive)
                                <a href="javascript:void(0)" class="btn btn-outline-primary btn-sm ms-md-2" data-bs-toggle="modal" data-bs-target="#inactiveStudentModal"  data-student-id="{{ $student->id }}">
                                        @lang('localizationkeys.InactivateStudent')
                                </a>
                                @endif
                            @endif
                        </div>
                    </div>
                    <!-- PROFILE + INFO -->
                    <div class="row g-3 mb-4">
                        <!-- PROFILE CARD -->
                        <div class="col-12 col-md-4 col-lg-3">
                            <div class="card bg-light">
                                <div class="text-center p-3">
                                    <img src="{{ asset($student->photo ?? $studentProfileImgPath) }}" class="img-fluid rounded-3 mb-2" style="max-height:180px" alt="Profile photo">
                                    <h5 class="mb-1">{{ $student->last_name }}</h5>
                                    <p class="mb-0 small">
                                        @lang('localizationkeys.StudentId'):
                                        {{ $promotion_info->id_card_number }}
                                    </p>
                                </div>
                                <ul class="list-group list-group-flush small">
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Class'):
                                        {{ $promotion_info->schoolClass->class_name }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Section'):
                                        {{ $promotion_info->section->section_name ?? 'N/A' }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Gender'):
                                        {{ $student->gender }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Phone'):
                                        {{ $student->phone }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.RegistrationNumber'):
                                        {{ $student->academic_info->board_reg_no }}
                                    </li>
                                </ul>
                            </div>
                        </div>
                        <!-- STUDENT INFO -->
                        <div class="col-12 col-md-8 col-lg-9">
                            <!-- STUDENT INFO CARD -->
                            <div class="p-3 mb-3 border rounded bg-white">
                                <h6>@lang('localizationkeys.StudentInfo')</h6>
                                <div class="table-responsive">
                                    <table class="table table-sm mt-3 no-bold-th no-bold-td">
                                        <tbody>
                                            <tr>
                                                <th>@lang('localizationkeys.NameInMyanmar'):</th>
                                                <td>{{ $student->first_name }}</td>
                                                <th>@lang('localizationkeys.NameInEnglish'):</th>
                                                <td>{{ $student->last_name }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.UserName'):</th>
                                                <td>{{ $student->username }}</td>
                                                <th>@lang('localizationkeys.DateOfBirth'):</th>
                                                <td> {{ $student->birthday ? \Carbon\Carbon::parse($student->birthday)->format('d-m-Y') : '' }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.NRCNumber'):</th>
                                                <td>{{ $student->nrc }}</td>
                                                <th>@lang('localizationkeys.Religion'):</th>
                                                <td>{{ $student->religion }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Nationality'):</th>
                                                <td>{{ $student->nationality }}</td>
                                                <th>@lang('localizationkeys.Address'):</th>
                                                <td>{{ $student->address }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.City'):</th>
                                                <td>{{ $student->city->city_name ?? 'N/A' }}</td>
                                                <th>@lang('localizationkeys.Township'):</th>
                                                <td>{{ $student->township->township_name ?? 'N/A' }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Bloodtype'):</th>
                                                <td>{{ $student->blood_type }}</td>
                                                <th>@lang('localizationkeys.Phone'):</th>
                                                <td>{{ $student->phone }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Gender'):</th>
                                                <td>{{ $student->gender }}</td>
                                                <th>@lang('localizationkeys.SchoolRegisteredYear'):</th>
                                                <td>{{ $student->school_registered_year }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.StayHostel'):</th>
                                                <td>{{ $student->is_stay_hostel ? 'Yes' : 'No' }}</td>
                                                <th>@lang('localizationkeys.TakeFerry'):</th>
                                                <td>{{ $student->is_take_ferry ? 'Yes' : 'No' }}</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>

                            <!-- PARENT INFO CARD -->
                            <div class="p-3 mb-3 border rounded bg-white">
                                <h6>@lang('localizationkeys.ParentInfo')</h6>
                                <div class="table-responsive">
                                    <table class="table table-sm mt-3 no-bold-th no-bold-td">
                                        <tbody>
                                            <tr>
                                                <th>@lang('localizationkeys.FatherName'):</th>
                                                <td>{{ $student->parent_info->father_name }}</td>
                                                <th>@lang('localizationkeys.MotherName'):</th>
                                                <td>{{ $student->parent_info->mother_name }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.FatherPhone'):</th>
                                                <td>{{ $student->parent_info->father_phone }}</td>
                                                <th>@lang('localizationkeys.MotherPhone'):</th>
                                                <td>{{ $student->parent_info->mother_phone }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.FatherNRC'):</th>
                                                <td>{{ $student->parent_info->nrc_father }}</td>
                                                <th>@lang('localizationkeys.MotherNRC'):</th>
                                                <td>{{ $student->parent_info->nrc_mother }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.FatherOccupation'):</th>
                                                <td>{{ $student->parent_info->father_occupation }}</td>
                                                <th>@lang('localizationkeys.MotherOccupation'):</th>
                                                <td>{{ $student->parent_info->mother_occupation }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Distinct'):</th>
                                                <td>{{ $student->distinct->distinct_name ?? 'N/A' }}</td>
                                                <th>@lang('localizationkeys.Division'):</th>
                                                <td>{{ $student->region->region_state_name ?? 'N/A' }}</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    @include('layouts.footer')
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="inactiveStudentModal" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <form method="POST" id="inactiveStudentForm">
                @csrf
                <div class="modal-header">
                    <h5 class="modal-title">
                        @lang('localizationkeys.InactivateStudent')
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">

                    <div class="mb-3">
                        <label class="form-label">@lang('localizationkeys.Reason')</label>
                        <textarea name="reason" class="form-control" rows="3" required></textarea>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">@lang('localizationkeys.InactiveDate')</label>
                        <input type="text"
                            name="is_inactive_date"
                            id="is_inactive_date"
                            autocomplete="off"
                            class="form-control"
                            value="{{ now()->format('d/m/Y') }}"> <!-- Match Flatpickr format -->
                    </div>

                    <input type="hidden" name="is_inactive" value="1">

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        @lang('localizationkeys.Cancel')
                    </button>
                    <button type="submit" class="btn btn-danger">
                        @lang('localizationkeys.Confirms')
                    </button>
                </div>

            </form>

        </div>
    </div>
</div>
<script>
document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('inactiveStudentModal');
    const form  = document.getElementById('inactiveStudentForm');

    modal.addEventListener('show.bs.modal', function (event) {
        const button = event.relatedTarget;
        const studentId = button.getAttribute('data-student-id');

        form.action = `/students/${studentId}/inactive`;
    });

    flatpickr("#is_inactive_date", {
        enableTime: false,
        dateFormat: "d/m/Y",
        // maxDate: "today"
    });
});
</script>
@endsection