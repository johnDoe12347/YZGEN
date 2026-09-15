@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-2">
                <div class="col ps-4">
                    <p class="fw-bold mb-3" style="font-size: 20px;" ><i class="bi bi-diagram-3"></i> @lang('localizationkeys.Class')</p>
                    <div class="row">
                        @isset($school_classes)
                            @foreach ($school_classes as $school_class)
                            @php
                                $total_sections = 0;
                            @endphp
                                <div class="col-12">
                                    <div class="card my-3">
                                        <div class="card-header bg-transparent">
                                            <ul class="nav nav-tabs card-header-tabs">
                                                <li class="nav-item">
                                                    <button class="nav-link active" data-bs-toggle="tab" data-bs-target="#class{{$school_class->id}}" role="tab" aria-current="true"><i class="bi bi-diagram-3"></i> {{$school_class->class_name}}</button>
                                                </li>
                                                <li class="nav-item ">
                                                    <button class="nav-link" data-bs-toggle="tab" data-bs-target="#class{{$school_class->id}}-syllabus" role="tab" aria-current="false"><i class="bi bi-journal-text"></i> @lang('localizationkeys.Syllabus')</button>
                                                </li>
                                                <li class="nav-item">
                                                    <button class="nav-link" data-bs-toggle="tab" data-bs-target="#class{{$school_class->id}}-courses" role="tab" aria-current="false"><i class="bi bi-journal-medical"></i>@lang('localizationkeys.Subjects')</button>
                                                </li>
                                            </ul>
                                        </div>
                                        <div class="card-body text-dark">
                                            <div class="tab-content">
                                                <div class="tab-pane fade show active" id="class{{$school_class->id}}" role="tabpanel">
                                                    <div class="accordion" id="accordionClass{{$school_class->id}}">
                                                        @isset($school_sections)
                                                            @foreach ($school_sections as $school_section)
                                                                @if ($school_section->class_id == $school_class->id)
                                                                    @php
                                                                        $total_sections++;
                                                                    @endphp
                                                                    <div class="accordion-item">
                                                                        <h2 class="accordion-header" id="headingClass{{$school_class->id}}Section{{$school_section->id}}">
                                                                        <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#accordionClass{{$school_class->id}}Section{{$school_section->id}}" aria-expanded="false" aria-controls="accordionClass{{$school_class->id}}Section{{$school_section->id}}">
                                                                            {{$school_section->section_name}}
                                                                        </button>
                                                                        </h2>
                                                                        <div id="accordionClass{{$school_class->id}}Section{{$school_section->id}}" class="accordion-collapse collapse" aria-labelledby="headingClass{{$school_class->id}}Section{{$school_section->id}}" data-bs-parent="#accordionClass{{$school_class->id}}">
                                                                            <div class="accordion-body">
                                                                                <p class="lead d-flex justify-content-between">
                                                                                    <span>@lang('localizationkeys.RoomNo') {{$school_section->room_no}}</span>
                                                                                    @can('edit sections')
                                                                                    <span><a href="{{route('section.edit', ['id' => $school_section->id])}}" role="button" class="btn btn-sm btn-outline-primary"><i class="bi bi-pencil"></i> @lang('localizationkeys.Edit')</a></span>
                                                                                    @endcan
                                                                                </p>
                                                                                <div class="list-group">
                                                                                    <a href="{{ route('student.list',['class_id'=>$school_class->id]) }}" class="list-group-item list-group-item-action d-flex justify-content-between align-items-center">
                                                                                        @lang('localizationkeys.ViewStudents')
                                                                                    </a>
                                                                                    <a href="{{ route('routine.listbyClassId',['class_id' => $school_class->id, 'section_id' => $school_section->id]) }}" class="list-group-item list-group-item-action d-flex justify-content-between align-items-center">
                                                                                        @lang('localizationkeys.ViewClassTimetable')
                                                                                    </a>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                @endif
                                                            @endforeach
                                                        @endisset
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade" id="class{{$school_class->id}}-syllabus" role="tabpanel">
                                                    @isset($school_class->syllabi)
                                                    <table class="table">
                                                        <thead>
                                                        <tr>
                                                            <th>#</th>
                                                            <th scope="col" class="">@lang('localizationkeys.Syllabus')</th>
                                                            <th scope="col">@lang('localizationkeys.Actions')</th>
                                                        </tr>
                                                        </thead>
                                                        <tbody>
                                                        @foreach ($school_class->syllabi as $syllabus)
                                                            <tr>
                                                            <td>{{ $loop->iteration }}</td>
                                                            <td>{{$syllabus->syllabus_name}}</td>
                                                            <td>
                                                                <div class="btn-group" role="group">
                                                                    <a href="{{ route('syllabus.edit', $syllabus->id) }}" role="button" class="btn btn-sm btn-outline-primary"> @lang('localizationkeys.Edit')</a>
                                                                </div>
                                                                <div class="btn-group" role="group">
                                                                    <a href="{{asset($syllabus->syllabus_file_path)}}" role="button" class="btn btn-sm btn-outline-primary"> @lang('localizationkeys.Download')</a>
                                                                </div>
                                                            </td>
                                                            </tr>
                                                        @endforeach
                                                        </tbody>
                                                    </table>
                                                    @endisset
                                                </div>
                                                <div class="tab-pane fade" id="class{{$school_class->id}}-courses" role="tabpanel">
                                                    @isset($school_class->courses)
                                                        <table class="table">
                                                            <thead>
                                                            <tr>
                                                                <th>#</th>
                                                                <th scope="col">@lang('localizationkeys.Subjects')</th>
                                                                <th scope="col">@lang('localizationkeys.Type')</th>
                                                                <th scope="col">@lang('localizationkeys.Actions')</th>
                                                            </tr>
                                                            </thead>
                                                            <tbody>
                                                                @foreach ($school_class->courses  as $index=> $course)
                                                            <tr>
                                                                <td>{{$index +1}}</td>
                                                                <td>{{$course->course_name}}</td>
                                                                <td>{{$course->course_type}}</td>
                                                                <td>
                                                                    @can('edit courses')
                                                                    <a href="{{route('course.edit', ['id' => $course->id])}}" class="btn btn-sm btn-outline-primary" role="button"> @lang('localizationkeys.Edit')</a>
                                                                    @endcan
                                                                    {{-- @can('delete courses') --}}
                                                                        <form action="{{ route('course.destroy', $course->id) }}" 
                                                                            method="POST" 
                                                                            style="display:inline-block;" 
                                                                            onsubmit="return confirm('Are you sure you want to delete this course?')">
                                                                            @csrf
                                                                            @method('DELETE')
                                                                            <button type="submit" class="btn btn-sm btn-outline-danger">
                                                                             @lang('localizationkeys.Delete')
                                                                            </button>
                                                                        </form>
                                                                    {{-- @endcan --}}
                                                                </td>
                                                            </tr>
                                                            @endforeach
                                                            </tbody>
                                                        </table>
                                                    @endisset
                                                </div>
                                            </div>
                                        </div>
                                        <div class="card-footer bg-transparent d-flex justify-content-between">
                                            @isset($total_sections)
                                                <span>Total Sections: {{$total_sections}}</span>
                                            @endisset
                                            @can('edit classes')
                                            <span><a href="{{route('class.edit', ['id' => $school_class->id])}}" class="btn btn-sm btn-outline-primary" role="button">@lang('localizationkeys.EditClass')</a></span>
                                            @endcan
                                        </div>
                                    </div>
                                </div>
                            @endforeach
                        @endisset
                    </div>
                </div>
            </div>
            @include('layouts.footer')
        </div>
    </div>
</div>
@endsection
