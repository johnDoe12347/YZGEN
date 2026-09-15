@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                @include('session-messages')

                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h3 class="fw-bold">@lang('localizationkeys.UnpaidTeachers')</h3>
                    <!-- Add button if needed, similar to student list -->
                    {{--
                    <a href="{{ route('teacherpayment.create') }}" class="btn btn-success">
                        <i class="bi bi-plus-circle me-1"></i> Add New Payment
                    </a>
                    --}}
                </div>

                <div class="table-responsive">
                    <table class="table table-bordered table-hover text-center align-middle">
                        <thead class="table-primary">
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.Name')</th>
                                <th>@lang('localizationkeys.Position')</th>
                                <th>@lang('localizationkeys.Grade')</th>
                                <th>@lang('localizationkeys.Subjects')</th>
                                <th>@lang('localizationkeys.LectureFees')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @forelse ($unpaidTeachers as $index => $teacher)
                                <tr>
                                    <td>{{ $index + 1 }}</td>
                                    <td>{{ $teacher->first_name }}</td>
                                    <td>{{$teacher->teacher_level}}</td>
                                    <td>{{ $teacher->assignedTeachers->schoolClass->class_name ?? 'N/A' }}</td>
                                    <td>{{ $teacher->assignedTeachers->courses->course_name ?? 'N/A' }}</td>
                                    <td>{{number_format($teacher->teacher_fees)}}</td>
                                </tr>
                            @empty
                                <tr>
                                    <td colspan="3" class="text-muted text-center">
                                        @lang('localizationkeys.AllPaidTeachers'){{ $month ? ' for ' . \Carbon\Carbon::create()->month($month)->format('F') : '' }}.
                                    </td>
                                </tr>
                            @endforelse
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>
@endsection