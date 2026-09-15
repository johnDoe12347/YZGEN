@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col">
                        <h1 class="display-6 my-2 fw-bold" style="font-size: 20px;">
                            <i class="bi bi-file-text"></i> @lang('localizationkeys.Exams')
                        </h1>
                        @include('session-messages')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="my-2">
                                <form action="{{route('exam.list')}}" method="GET" class="row">
                                        <div class="col-lg-3 col-md-6">
                                            <label for="">@lang('localizationkeys.SelectClass')</label>
                                            <select class="form-select" aria-label="Class" name="class_id">
                                                @isset($classes)
                                                    @foreach ($classes as $school_class)
                                                        <option value="{{$school_class->id}}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                                            {{$school_class->class_name}}
                                                        </option>
                                                    @endforeach
                                                @endisset
                                            </select>
                                        </div>
                                        {{-- <div class="col-lg-3 col-md-6 mt-1 mt-md-0">
                                            <label for="">@lang('localizationkeys.SelectSemester')</label>
                                            <select class="form-select" aria-label="Status" name="semester_id">
                                                @isset($semesters)
                                                    @foreach ($semesters as $semester)
                                                        <option value="{{$semester->id}}">{{$semester->semester_name}}</option>
                                                    @endforeach
                                                @endisset
                                            </select>
                                        </div> --}}
                                        <div class="col mt-4 d-flex justify-content-end align-items-end gap-2">
                                            <button type="submit" class="btn btn-outline-primary">
                                                @lang('localizationkeys.Search')</button>
                                        {{-- </div> --}}
                                          @if (Auth::check() && Auth::user()->role == 'Admin')
                                         {{-- <div class="col mt-4"> --}}
                                        <a href="{{ route('exam.create') }}" class="btn btn-outline-primary btn">
                                            @lang('localizationkeys.AddNew')
                                        </a>
                                @endif
                                    </div>
                                </form>
                                <div class="bg-white-10 mt-4 p-3 border shadow-sm" style="overflow: auto">
                                    <table class="table table-responsive">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th scope="col">@lang('localizationkeys.ExamName')</th>
                                                <th scope="col">@lang('localizationkeys.Subjects')</th>
                                                <th scope="col">@lang('localizationkeys.StartDate')</th>
                                                <th scope="col">@lang('localizationkeys.EndDate')</th>
                                                <th scope="col">@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            @foreach ($exams as $index => $exam)
                                                @if (Auth::user()->role == "Admin")
                                                    <tr>
                                                        <td>{{$index + 1}}</td>
                                                        <td>{{$exam->exam_name}}</td>
                                                        <td>{{ $exam->course->course_name ?? 'N/A' }}</td>
                                                        <td>{{$exam->start_date}}</td>
                                                        <td>{{$exam->end_date}}</td>
                                                        <td>
                                                            <div class="btn-group" role="group">
                                                                <a href="{{ route('exam.rule.create', ['exam_id' => $exam->id]) }}"
                                                                    role="button"
                                                                    class="btn btn-sm btn-outline-primary {{ $exam->examRule ? 'disabled' : '' }}"
                                                                    aria-disabled="{{ $exam->examRule ? 'true' : 'false' }}">
                                                                    @lang('localizationkeys.AddRules')
                                                                </a>
                                                                <a href="{{ route('exam.rule.list', ['exam_id' => $exam->id]) }}"
                                                                    role="button" class="btn btn-sm btn-outline-primary">
                                                                    @lang('localizationkeys.ViewRules')
                                                                </a>
                                                                {{-- Edit Button --}}
                                                                <a href="{{ route('exam.edit', $exam->id) }}"
                                                                    class="btn btn-sm btn-outline-primary">
                                                                    
                                                                    @lang('localizationkeys.Edit')
                                                                </a>
                                                                {{-- Delete Form --}}
                                                                <form action="{{ route('exam.delete', $exam->id) }}" method="POST"
                                                                    style="display:inline;">
                                                                    @csrf
                                                                    @method('DELETE')
                                                                    <button type="submit" class="btn btn-sm btn-outline-danger"
                                                                        onclick="return confirm('Are you sure you want to delete this record?');">
                                                                        @lang('localizationkeys.Delete')
                                                                    </button>
                                                                </form>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                @elseif(Auth::user()->role == "Teacher")
                                                    @foreach ($teacher_courses as $teacher_course)
                                                        @if ($exam->course->id != $teacher_course->course_id)
                                                            @continue
                                                        @else
                                                            <tr>
                                                                <td>{{$exam->exam_name}}</td>
                                                                <td>{{$exam->course->course_name}}</td>
                                                                <td>{{$exam->created_at}}</td>
                                                                <td>{{$exam->start_date}}</td>
                                                                <td>{{$exam->end_date}}</td>
                                                                <td>
                                                                    <div class="btn-group" role="group">
                                                                        <a href="{{route('exam.rule.create', ['exam_id' => $exam->id])}}"
                                                                            role="button" class="btn btn-sm btn-outline-primary"><i
                                                                                class="bi bi-plus"></i>@lang('localizationkeys.AddRules')</a>
                                                                        <a href="{{route('exam.rule.list', ['exam_id' => $exam->id])}}"
                                                                            role="button" class="btn btn-sm btn-outline-primary"><i
                                                                                class="bi bi-eye"></i> @lang('localizationkeys.ViewRules')</a>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        @endif
                                                    @endforeach
                                                @endif
                                            @endforeach
                                        </tbody>
                                    </table>
                                    {{$exams->links()}}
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