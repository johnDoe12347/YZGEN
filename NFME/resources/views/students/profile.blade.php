@extends('layouts.app')
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp

@section('content')
    <style>
        .info-label {
            min-width: 120px;
            display: inline-block;
            font-weight: 500;
        }

        @media (max-width: 576px) {
            .info-label {
                min-width: 90px;
            }

            .list-group-item {
                font-size: 13px;
            }

            .card-body h5 {
                font-size: 1rem;
            }
        }

        .no-bold-th th {
            font-weight: normal !important;
        }

        .no-bold-td td {
            font-weight: bold !important;
        }

        .profile-img {
            width: 150px;
            height: 150x;
            object-fit: cover;
            /* keeps image ratio, crops nicely */
        }
    </style>

    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <!-- Header -->
                        <div class="d-flex justify-content-between align-items-center flex-wrap">
                            <p class="display-6 mb-3 fw-bold" style="font-size: 1.6rem;">
                                @lang('localizationkeys.StudentInfo')
                            </p>
                            <div>
                                <a href="{{ url()->previous() }}" class="btn btn-sm btn-primary ms-2">
                                    @lang('localizationkeys.Back')
                                </a>
                                {{-- @if(!$student->is_inactive)
                                <a href="javascript:void(0)" class="btn btn-outline-primary btn-sm ms-md-2"
                                    data-bs-toggle="modal" data-bs-target="#inactiveStudentModal"
                                    data-student-id="{{ $student->id }}">
                                    @lang('localizationkeys.InactivateStudent')
                                </a>
                                @endif --}}
                                @if (Auth::check() && Auth::user()->role == 'Admin')
                                    <a href="{{ route('student.password.edit', $student->id) }}" hidden>
                                        @lang('localizationkeys.ResetPassword')
                                    </a>
                                @endif
                            </div>
                        </div>
                        <!-- Content -->
                        <div class="mb-4">
                            <div class="row">
                                <!-- Profile Card -->
                                <div class="col-12 col-lg-4 mb-3 mb-md-0">
                                    <div class="card bg-light h-100 ">
                                        @if($isEnableServer)
                                            {{-- server photo --}}
                                            <div class="px-5 pt-2 text-center">
                                                <img src="{{ asset('/storage/app/public/' . $student->photo ?? 'public/imgs/profile.png') }}"
                                                    class="rounded-3     card-img-top img-fluid" alt="Profile photo"
                                                    style="max-width:100%; height:165px; padding:5px;">
                                            </div>
                                        @else
                                            {{-- local photo --}}
                                            <div class="px-5 pt-2 text-center">
                                                <img src="{{ asset('storage/' . $student->photo ?? 'public/imgs/profile.png') }}"
                                                    class="rounded-3 card-img-top img-fluid" alt="Profile photo"
                                                    style="max-width:100%; height:165px; padding:5px;">
                                            </div>
                                        @endif
                                        <div class="card-body text-center">
                                            <h5 class="fw-bold">{{ $student->student_name }}</h5>
                                        </div>
                                        <ul class="list-group list-group-flush mb-3 mb-md-0 w-100 ">
                                            <li class="list-group-item d-flex justify-content-between">
                                                <span class="info-label">@lang('localizationkeys.Level'):</span>
                                                <span class="fw-bold">{{ $student->level }}</span>
                                            </li>
                                            <li class="list-group-item d-flex justify-content-between">
                                                <span class="info-label">@lang('localizationkeys.DateofBirth'):</span>
                                                <span class="fw-bold">
                                                    {{
                                                        \App\Helpers\NumberHelper::formatByLocale($student->dob->format('d-m-Y'))
                                                    }}
                                                </span>
                                            </li>
                                            <li class="list-group-item d-flex justify-content-between">
                                                <span class="info-label">@lang('localizationkeys.Age'):</span>
                                                <span class="fw-bold text-end text-nowrap">
                                                    @php
                                                        $dob = $student->dob;
                                                        $today = now();
                                                        $years = $today->year - $dob->year;
                                                        $months = $today->month - $dob->month;
                                                        if ($months < 0) {
                                                            $years--;
                                                            $months += 12;
                                                        }
                                                        $yearPart = \App\Helpers\NumberHelper::formatByLocale($years);
                                                        $monthPart = \App\Helpers\NumberHelper::formatByLocale($months);
                                                    @endphp
                                                    {{ $yearPart }} @lang('localizationkeys.Year') {{ $monthPart }}
                                                    @lang('localizationkeys.Month')
                                                </span>
                                            </li>
                                            <li class="list-group-item d-flex justify-content-between">
                                                <span class="info-label">@lang('localizationkeys.Gender'):</span>
                                                <span class="fw-bold">{{ $student->gender }}</span>
                                            </li>
                                        </ul>
                                    </div>
                                </div>

                                <!-- Info Section -->
                                <div class="col-12 col-lg-8">
                                    <!-- Student Info -->
                                    <div class="p-3 mb-3 border rounded bg-white">
                                        <h6 class="fw-bold">@lang('localizationkeys.StudentInfo')</h6>
                                        <div class="row">
                                            <div class="col-lg-6 mb-2 mb-md-0">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <p class="mb-1">@lang('localizationkeys.Name'):</p>
                                                        <p class="mb-1">@lang('localizationkeys.NRCNumber'):</p>
                                                        <p class="mb-1">@lang('localizationkeys.RegionStates'):</p>
                                                    </div>
                                                    <div class="col-6">
                                                        <p class="mb-1 fw-bold">{{ $student->student_name }}</p>
                                                        <p class="mb-1 fw-bold">
                                                            {{ empty($student->nrc) ? 'Not specified' : $student->nrc }}
                                                        </p>
                                                        <p class="mb-1 fw-bold">
                                                            {{ $student->schoolInfo->regionState->region_state_name }}
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-lg-6">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <p class="mb-1">@lang('localizationkeys.Distinct'):</p>
                                                        <p class="mb-1">@lang('localizationkeys.Township'):</p>
                                                    </div>
                                                    <div class="col-6">
                                                        <p class="mb-1 fw-bold">
                                                            {{ $student->distinct->distinct_name ?? 'Not specified' }}
                                                        </p>
                                                        <p class="mb-1 fw-bold">
                                                            {{ $student->township->township_name ?? 'Not specified' }}
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <!-- Parent Info -->
                                    <div class="p-3 mb-3 border rounded bg-white">
                                        <h6 class="fw-bold">@lang('localizationkeys.ParentInfo')</h6>
                                        <div class="row">
                                            <div class="col-md-6 mb-2 mb-md-0">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <p class="mb-1">@lang('localizationkeys.FatherName'):</p>
                                                        <p class="mb-1">@lang('localizationkeys.MotherName'):</p>
                                                    </div>
                                                    <div class="col-6">
                                                        <p class="mb-1 fw-bold">{{ $student->parentInfo->father_name }}</p>
                                                        <p class="mb-1 fw-bold">{{ $student->parentInfo->mother_name }}</p>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <p class="mb-1">@lang('localizationkeys.Address'):</p>
                                                    </div>
                                                    <div class="col-6">
                                                        <p class="mb-1 fw-bold">
                                                            {{ $student->parentInfo->parent_address }}
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <!-- Student Attachments -->
                                    <div class="p-3 mb-3 border rounded bg-white">
                                        <h6 class="fw-bold">@lang('localizationkeys.AttachDocuments')</h6>
                                        @if($student->attachFiles && $student->attachFiles->count() > 0)
                                            <ul class="list-group list-group-flush">
                                                @foreach($student->attachFiles as $file)
                                                    <li class="list-group-item d-flex justify-content-between align-items-center">
                                                        <div>
                                                            @php
                                                                $icon = match (strtolower(pathinfo($file->file_path, PATHINFO_EXTENSION))) {
                                                                    'jpg', 'jpeg', 'png', 'gif' => 'fa-regular fa-image',
                                                                    'pdf' => 'fa-regular fa-file-pdf',
                                                                    'doc', 'docx' => 'fa-regular fa-file-word',
                                                                    default => 'fa-regular fa-file',
                                                                };
                                                            @endphp
                                                            <i class="{{ $icon }}"></i>
                                                            @if ($isEnableServer)
                                                                {{-- server document --}}
                                                                <a href="{{ asset('storage/app/public/' . $file->file_path) }}"
                                                                    download="{{ $file->document_name }}">{{ $file->document_name }}</a>
                                                            @else
                                                                {{-- local document --}}
                                                                <a href="{{ asset('storage/' . $file->file_path) }}"
                                                                    download="{{ $file->document_name }}">{{ $file->document_name }}</a>
                                                            @endif
                                                        </div>
                                                    </li>
                                                @endforeach
                                            </ul>
                                        @else
                                            <p class="text-muted mb-0">No files uploaded</p>
                                            @if (Auth::check() && Auth::user()->role === 'Admin')
                                                <a href="{{ route('student.edit', $student->id) }}"
                                                    class="btn btn-sm btn-outline-primary">
                                                    @lang('localizationkeys.Upload')
                                                </a>
                                            @endif
                                        @endif
                                    </div>
                                    
                                    @if($student->certificate)
                                        <div class="p-3 mb-3 border rounded bg-white">
                                            <h6 class="fw-bold">@lang('localizationkeys.DownloadCertificate')</h6>
                                                @php
                                                    $file = $student->certificate;
                                                    $extension = strtolower(pathinfo($file->file_path, PATHINFO_EXTENSION));
                                                    $icon = match ($extension) {
                                                        'jpg','jpeg','png','gif' => 'fa-regular fa-image',
                                                        'pdf' => 'fa-regular fa-file-pdf',
                                                        'doc','docx' => 'fa-regular fa-file-word',
                                                        default => 'fa-regular fa-file',
                                                    };
                                                @endphp
                                                <div class="d-flex align-items-center">
                                                    <i class="{{ $icon }} me-2"></i>
                                                    @if ($isEnableServer)
                                                        {{-- server document --}}
                                                        <a href="{{ asset('storage/app/public/' . $file->file_path) }}" download="{{ $file->file_path }}">{{ $file->file_path }}</a>
                                                    @else
                                                        {{-- local document --}}
                                                        <a href="{{ asset('storage/' . $file->file_path) }}" download="{{ $file->file_path }}">{{ $file->file_path }}</a>
                                                    @endif
                                                    
                                                </div>
                                        </div>
                                    @endif
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                @include('layouts.footer')
            </div>
        </div>
    </div>

@endsection