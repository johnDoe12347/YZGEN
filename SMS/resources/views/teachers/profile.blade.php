@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
        if ($isEnableServer) {
            $teacherProfileImgPath = $imagePathPrefix . '/studentDashboardImg/studentProfile.png';
        } else {
            $teacherProfileImgPath = '/studentDashboardImg/studentProfile.png';
        }   
@endphp
@section('content')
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
                            @lang('localizationkeys.TeacherProfile')
                        </p>
                        <div>
                            @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                            <a href="{{ url()->previous() }}" class="btn btn-outline-primary btn-sm mb-1 mb-md-0">
                                @lang('localizationkeys.Back')
                            </a>
                                <a href="{{ route('student.password.edit', $teacher->id) }}" class="btn btn-outline-primary btn-sm ms-md-2">
                                    @lang('localizationkeys.ResetPassword')
                                </a>
                            @endif
                        </div>
                    </div>

                    <!-- PROFILE + INFO -->
                    <div class="row g-3 mb-4">
                        <!-- PROFILE CARD -->
                        <div class="col-12 col-md-4 col-lg-3">
                            <div class="card bg-light">
                                <div class="text-center p-3">
                                    <img src="{{ asset($teacher->photo ?? $teacherProfileImgPath) }}"
                                        class="img-fluid rounded-3 mb-2" style="max-height:180px" alt="Profile photo">
                                    <h5 class="mb-0">{{ $teacher->first_name }}</h5>
                                    <h5 class="mb-1">{{ $teacher->last_name }}</h5>
                                </div>
                                <ul class="list-group list-group-flush small">
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Gender'):
                                        {{ $teacher->gender }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Phone'):
                                        {{ $teacher->phone }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.Position'):
                                        {{ $teacher->teacher_level }}
                                    </li>
                                    <li class="list-group-item">
                                        @lang('localizationkeys.JoinedDate'):
                                        {{ $teacher->joined_date }}
                                    </li>
                                </ul>
                            </div>
                        </div>

                        <!-- TEACHER INFO -->
                        <div class="col-12 col-md-8 col-lg-9">
                            <div class="p-3 mb-3 border rounded bg-white">
                                <h6>@lang('localizationkeys.TeacherInfo')</h6>
                                <div class="table-responsive">
                                    <table class="table table-sm mt-3">
                                        <tbody>
                                            <tr>
                                                <th>@lang('localizationkeys.NameInMyanmar'):</th>
                                                <td>{{ $teacher->first_name }}</td>
                                                <th>@lang('localizationkeys.NameInEnglish'):</th>
                                                <td>{{ $teacher->last_name }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.UserName'):</th>
                                                <td>{{ $teacher->username }}</td>
                                                <th>@lang('localizationkeys.Nationality'):</th>
                                                <td>{{ $teacher->nationality }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Education'):</th>
                                                <td>{{ $teacher->education }}</td>
                                                <th>@lang('localizationkeys.NRCNumber'):</th>
                                                <td>{{ $teacher->nrc }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.RegionStates'):</th>
                                                <td>{{ $teacher->region->region_state_name ?? 'N/A' }}</td>
                                                <th>@lang('localizationkeys.Distinct'):</th>
                                                <td>{{ $teacher->distinct->distinct_name ?? 'N/A' }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.City'):</th>
                                                <td>{{ $teacher->city->city_name ?? 'N/A' }}</td>
                                                <th>@lang('localizationkeys.Township'):</th>
                                                <td>{{ $teacher->township->township_name ?? 'N/A' }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Address'):</th>
                                                <td>{{ $teacher->address }}</td>
                                                <th>@lang('localizationkeys.Phone'):</th>
                                                <td>{{ $teacher->phone }}</td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.Subjects'):</th>
                                                <td>
                                                    @foreach($assignments as $assignment)
                                                        {{ $assignment->courses->course_name ?? 'N/A' }}<br>
                                                    @endforeach
                                                </td>
                                                <th>@lang('localizationkeys.Class'):</th>
                                                <td>
                                                    @foreach($assignments as $assignment)
                                                        {{ $assignment->schoolClass->class_name ?? 'N/A' }}<br>
                                                    @endforeach
                                                </td>
                                            </tr>
                                            <tr>
                                                <th>@lang('localizationkeys.TRC'):</th>
                                                <td>
                                                    {{ $teacher->trc === '-' ? $teacher->nrc : ($teacher->trc ?? $teacher->nrc) }}
                                                </td>
                                                <th>@lang('localizationkeys.Remarks'):</th>
                                                <td>{{ $teacher->remarks ?? 'N/A' }}</td>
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
@endsection