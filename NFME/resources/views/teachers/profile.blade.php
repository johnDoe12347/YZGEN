@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <div class="d-flex justify-content-between align-items-center">
                            <p class="display-6 mb-3 fw-bold" style="font-size: 1.6rem;">
                                @lang('localizationkeys.TeacherProfile')
                            </p>
                            @if (Auth::check() && Auth::user()->role == 'Admin')
                                <a
                                    href="{{ route('student.password.edit', $teacher->id) }}">@lang('localizationkeys.ResetPassword')</a>
                            @endif
                        </div>
                        <div class="mb-4">
                            <div class="row">
                                <div class="col-sm-4 col-md-3">
                                    <div class="card bg-light">
                                        <div class="px-5 pt-2">
                                            @if (isset($teacher->photo))
                                                <img src="{{asset($teacher->photo)}}" class="rounded-3 card-img-top"
                                                    alt="Profile photo">
                                            @else
                                                <img src="{{asset('imgs/profile.png')}}" class="rounded-3 card-img-top"
                                                    alt="Profile photo">
                                            @endif
                                        </div>
                                        <div class="card-body text-center">
                                            <h5 class="card-title">{{$teacher->first_name}} </h5>
                                            <h5>{{$teacher->last_name}}</h5>
                                        </div>
                                        <ul class="list-group list-group-flush">
                                            <li class="list-group-item">@lang('localizationkeys.Gender'):
                                                {{$teacher->gender}}
                                            </li>
                                            <li class="list-group-item">@lang('localizationkeys.Phone'): {{$teacher->phone}}
                                            </li>
                                            <li class="list-group-item">@lang('localizationkeys.Position'):
                                                {{$teacher->teacher_level}}
                                            </li>
                                        </ul>
                                    </div>
                                </div>
                                <div class="col-sm-8 col-md-9">
                                    <div class="p-3 mb-3 border rounded bg-white">
                                        <h6>@lang('localizationkeys.TeacherInfo')</h6>
                                        <table class="table table-responsive mt-3">
                                            <tbody>
                                                <tr>
                                                    <th scope="row">အမည်-မြန်မာဘာသာဖြင့်:</th>
                                                    <td>{{$teacher->first_name}}</td>
                                                    <th scope="row">Name In English:</th>
                                                    <td>{{$teacher->last_name}}</td>
                                                </tr>
                                                <tr>
                                                    <th scope="row">@lang('localizationkeys.UserName'):</th>
                                                    <td>{{$teacher->username}}</td>
                                                    <th scope="row">@lang('localizationkeys.Nationality'):</th>
                                                    <td>{{$teacher->nationality}}</td>
                                                </tr>
                                                <tr>
                                                </tr>
                                                <tr>
                                                    <th>@lang('localizationkeys.Education'):</th>
                                                    <td>{{$teacher->education}}</td>
                                                    <th>@lang('localizationkeys.NRCNumber'):</th>
                                                    <td>{{$teacher->nrc}}</td>
                                                </tr>
                                                <tr>
                                                    <th>@lang('localizationkeys.City'):</th>
                                                    <td>{{ $teacher->city->city_name ?? 'Not specified' }}</td>
                                                    <th>@lang('localizationkeys.Township'):</th>
                                                    <td>{{ $teacher->township->township_name ?? 'Not specified' }}</td>
                                                </tr>
                                                <tr>
                                                    <th scope="row">@lang('localizationkeys.Address'):</th>
                                                    <td>{{$teacher->address}}</td>
                                                    <th scope="row">@lang('localizationkeys.Phone'):</th>
                                                    <td>{{$teacher->phone}}</td>
                                                </tr>
                                                <tr>
                                                    <th scope="row">@lang('localizationkeys.Subjects'):</th>
                                                    <td>
                                                        @foreach($assignments as $assignment)
                                                            {{ $assignment->courses->course_name ?? 'N/A' }}<br>
                                                        @endforeach
                                                    </td>
                                                    <th scope="row">@lang('localizationkeys.Class'):</th>
                                                    <td>
                                                        @foreach($assignments as $assignment)
                                                            {{ $assignment->schoolClass->class_name ?? 'N/A' }}<br>
                                                        @endforeach
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <th>@lang('localizationkeys.TRC'):</th>
                                                    <td>@if($teacher->trc === '-')
                                                        {{ $teacher->nrc }}
                                                    @else
                                                            {{ $teacher->trc ?? $teacher->nrc }}
                                                        @endif
                                                    </td>
                                                    <th>@lang('localizationkeys.Remarks'):</th>
                                                    <td>{{ $teacher->remarks ?? 'Not specified' }}</td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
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