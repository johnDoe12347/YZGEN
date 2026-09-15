@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h3 class="fw-bold">@lang('localizationkeys.UnpaidStudents')</h3>
                    <a href="{{ route('schoolfeespayment.create') }}" class="btn btn-outline-primary">
                        <i class="bi bi-plus-circle me-1"></i> @lang('localizationkeys.AddNewPayment')
                    </a>
                </div>
                <div class="table-responsive">
                    <table class="table table-bordered table-hover text-center align-middle">
                        <thead class="table-primary">
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.StudentId')</th>
                                <th>@lang('localizationkeys.Name')</th>
                                <th>@lang('localizationkeys.Grade')</th>
                                <th>@lang('localizationkeys.SchoolFeesAmount')</th>
                                <th>@lang('localizationkeys.FeesType')</th>
                                <th>@lang('localizationkeys.SchoolFeesDueDays')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @forelse ($unpaidStudents as $index => $student)
                                <tr>
                                    <td>{{ $index + 1 }}</td>
                                    <td>{{ $student->promotion->id_card_number ?? 'N/A' }}</td>
                                    <td>{{ $student->first_name ?? 'N/A' }}</td>
                                    <td>{{ $student->promotion->schoolClass->class_name ?? 'N/A' }}</td>
                                    <td>{{ number_format($student->promotion->schoolClass->class_fees ?? 0) }}</td>
                                    <td>{{ $student->promotion->schoolClass->class_fees_type ?? 'N/A' }}</td>
                                    <td>{{ $student->promotion->schoolClass->class_fees_due_day ?? 'N/A' }}</td>
                                </tr>
                            @empty
                                <tr>
                                    <td colspan="7" class="text-center text-muted">
                                        @lang('localizationkeys.NoDataFound')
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