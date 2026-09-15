@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h1 class="display-6 mb-3"><i class="bi bi-calendar4-range"></i>
                            @lang('localizationkeys.ClassTimetable')</h1>

                        @php
                            function getDayName($weekday)
                            {
                                if ($weekday == 1) {
                                    return "MONDAY";
                                } else if ($weekday == 2) {
                                    return "TUESDAY";
                                } else if ($weekday == 3) {
                                    return "WEDNESDAY";
                                } else if ($weekday == 4) {
                                    return "THURSDAY";
                                } else if ($weekday == 5) {
                                    return "FRIDAY";
                                } else if ($weekday == 6) {
                                    return "SATURDAY";
                                } else if ($weekday == 7) {
                                    return "SUNDAY";
                                } else {
                                    return "Noday";
                                }
                            }
                        @endphp
                        @if(count($routines) > 0)
                            <div class="bg-white p-3 border shadow-sm">
                                <table class="table table-bordered text-center">
                                    <tbody>
                                        @foreach($routines as $day => $courses)
                                            <tr>
                                                <th>{{getDayName($day)}}</th>
                                                @php
                                                    $courses = $courses->sortBy('start');
                                                @endphp
                                                @foreach($courses as $course)
                                                    <td>
                                                        <span>{{$course->course->course_name}}</span>
                                                        <div>
                                                            {{ date('h:iA', strtotime($course->start)) }} -
                                                            {{ date('h:iA', strtotime($course->end)) }}
                                                        </div>
                                                        <div>
                                                            <span class="badge bg-secondary">{{$course->schoolClass->class_name}}</span>
                                                            <span class="badge bg-secondary">{{$course->section->section_name}}</span>
                                                        </div>
                                                    </td>
                                                @endforeach
                                            </tr>
                                        @endforeach
                                    </tbody>
                                </table>
                            </div>
                        @else
                            <div class="p-3 bg-white border shadow-sm">@lang('localizationkeys.NoDataFound')</div>
                        @endif
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection