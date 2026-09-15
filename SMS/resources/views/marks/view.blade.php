@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <h3 class="my-3">@lang('localizationkeys.ViewStudentMarks')</h3>

                <!-- Filter Form -->
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form method="GET" action="{{ route('marks.view') }}" class="row mb-4 align-items-end">
                        @unless(auth()->user()->role == 'Student')
                        <div class="col-md-3">
                            <label for="class_id" class="form-label">@lang('localizationkeys.SelectClass')</label>
                            <select name="class_id" id="class_id" class="form-select" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.SelectClass')</option>
                                @foreach($school_classes as $class)
                                    <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                        {{ $class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>
                         @endunless                    

                        <div class="col-md-4 col-lg-3">
                            <label for="chapter_end_type_id" class="form-label">@lang('localizationkeys.SelectExam')</label>
                                <select class="form-select" name="chapter_end_type_id" id="chapter_end_type_id" onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.SelectExam')</option>
                                        @foreach ($chapter_end_name as $exam)
                                            <option value="{{ $exam->id }}" {{ request('chapter_end_type_id') == $exam->id ? 'selected' : '' }}>
                                                {{ $exam->chapter_end_name }}
                                            </option>
                                        @endforeach
                                </select>
                        </div>
                        @unless(auth()->user()->role == 'Student')
                        <div class="col-md-3">
                            <label for="search" class="form-label">@lang('localizationkeys.SearchStudent')</label>
                            <input type="text" id="search" name="search" class="form-control"
                                value="{{ request('search') }}" placeholder="Enter student name">
                        </div>
                        <div class="col d-flex justify-content-end align-items-end mb-1 mt-2 mt-lg-0 mb-md-0">
                            <a href="{{route('course.mark.create') }}" class="btn btn-outline-primary "
                                style="width: fit-content">
                               @lang('localizationkeys.GiveMarks')
                            </a>
                        </div>
                         @endunless
                    </form>
                    <!-- Marks Display -->
                    @if(count($marks))
                        <div class="table-responsive" style="max-height: 500px; overflow-y: auto;">
                            @php
                                $groupedMarks = $marks->groupBy('student_id');
                                $isPassed = false;
                                $Sindex = 0;
                            @endphp

                            @foreach($groupedMarks as $studentId => $studentMarks)
                                @php
                                    $Sindex += 1;
                                    $student = $studentMarks->first()->student;
                                    $totalMarks = $studentMarks->sum('marks');

                                    foreach ($studentMarks as $i => $mark) {
                                        if ($mark->marks >= $mark->exam->examRule->pass_marks) {//30>=40,80=>40
                                            $isPassed = true;
                                            continue;
                                        } else {
                                            $isPassed = false;
                                            break;
                                        }
                                    }
                                @endphp
                                <div class="mb-2">
                                    <div class="bg-light d-flex flex-wrap justify-content-between align-items-center px-3 py-2">
                                        <h5 class="mb-0 fs-6 fs-md-5">
                                            ({{$Sindex}})
                                            @lang('localizationkeys.StudentId'):{{$student->promotion->id_card_number}} @lang('localizationkeys.Name'): {{ $student->first_name }}
                                        </h5>
                                        <p class="pt-3 pe-2">( <strong>@lang('localizationkeys.Total'): {{ $totalMarks }}</strong> @lang('localizationkeys.Marks')) <strong
                                                class="{{ $isPassed ? 'text-success' : 'text-danger' }}">{{ $isPassed ? 'Passed' : 'Failed' }}</strong>
                                        </p>
                                    </div>
                                    <div class="table-responsive">
                                        <table class="table table-bordered table-hover align-middle bg-white-10">
                                            <thead class="table-secondary">
                                                <tr>
                                                    <th>#</th>
                                                    <th>@lang('localizationkeys.Exams')</th>
                                                    <th>@lang('localizationkeys.Subjects')</th>
                                                    <th>@lang('localizationkeys.GiveMarks')</th>
                                                    <th>@lang('localizationkeys.PassMarks')</th>
                                                    <th>@lang('localizationkeys.Marks')</th>
                                                    <th>@lang('localizationkeys.StartDate')</th>
                                                    @if(auth()->user()->role == 'Admin')
                                                    <th>@lang('localizationkeys.Actions')</th>
                                                    @endif
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @foreach($studentMarks as $i => $mark)
                                                    <tr>
                                                        <td>{{ $i + 1 }}</td>
                                                        <td>{{ $mark->exam->exam_name ?? '-' }}</td>
                                                        <td>{{ $mark->exam->course->course_name ?? '-' }}</td>
                                                        <th>{{$mark->exam->examRule->total_marks}}</th>
                                                        <th>{{$mark->exam->examRule->pass_marks}}</th>
                                                        <td>{{ $mark->grade }}/{{$mark->marks}}</td>
                                                        <td>{{ \Carbon\Carbon::parse($mark->exam->start_date)->format('d-M-Y') }}</td>
                                                         @if(auth()->user()->role == 'Admin')
                                                        <td>                                                          
                                                            <a href="{{ route('marks.edit', $mark->id) }}"
                                                                class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                                            <form action="{{ route('marks.destroy', $mark->id) }}" method="POST"
                                                                style="display:inline-block;"
                                                                onsubmit="return confirm('Are you sure you want to delete this mark?');">
                                                                @csrf
                                                                @method('DELETE')
                                                                <button type="submit"
                                                                    class="btn btn-sm btn-outline-danger">@lang('localizationkeys.Delete')</button>
                                                            </form>                                                          
                                                        </td>
                                                         @endif
                                                    </tr>
                                                @endforeach
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            @endforeach
                        </div>
                    @else
                        <div class="alert alert-warning mt-4">@lang('localizationkeys.NoDataFound')</div>
                    @endif
                </div>
            </div>
        </div>
    </div>

    <script>
        let searchTimeout;
        document.getElementById('search').addEventListener('keyup', function () {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                this.form.submit();
            }, 500); // 500ms debounce
        });
        window.onload = function () {
            const searchInput = document.getElementById('search');
            if (searchInput) {
                searchInput.focus();
                // Move cursor to end
                const val = searchInput.value;
                searchInput.value = '';
                searchInput.value = val;
            }
        };
    </script>
@endsection